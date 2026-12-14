using EquipTrack.Models;
using EquipTrack.Repositories;
using EquipTrack.Services;
using Microsoft.Data.SqlClient;
using System.Text.RegularExpressions;
using EquipTrack;
using System.Reflection;
using System.Drawing.Printing;

internal static class Checks
{
    [STAThread]
    static void Main(string[] args)
    {
        if (args.Length > 0)
        {
            if (args[0] == "restart")
            {
                var target = new SqlConnectionStringBuilder(SqlConnectionFactory.ConnectionString);
                if (!target.InitialCatalog.StartsWith("EquipTrackTest_") || !RepositoryFactory.IsUsingSql)
                    throw new Exception("Invalid test database");
                EquipTrack.Program.PrepareData((message, title) => throw new Exception(message));
                Check("T54 fresh process", new EquipmentManager().FindByAssetTag("TEST-001").Status == EquipmentStatus.Retired);
            }
            else if (args[0] == "xml") TestXmlStartup();
            else throw new ArgumentException();
            return;
        }
        string db = "EquipTrackTest_" + Guid.NewGuid().ToString("N");
        string master = @"Server=(localdb)\MSSQLLocalDB;Integrated Security=true;TrustServerCertificate=true;Database=master";
        string config = typeof(Checks).Assembly.Location + ".config";
        if (File.Exists(config)) throw new Exception("Unexpected test configuration");
        string connection = new SqlConnectionStringBuilder(master) { InitialCatalog = db }.ToString();
        string settings = $"""
                <configuration>
                  <appSettings><add key="UseSqlDatabase" value="true"/></appSettings>
                  <connectionStrings><add name="EquipTrackDb" connectionString="{connection}"/></connectionStrings>
                </configuration>
                """;

        File.WriteAllText(config, settings);
        AppContext.SetData("APP_CONFIG_FILE", config);
        try { Run(master, db, connection); }
        finally { File.Delete(config); }
    }

    static void Child(string mode)
    {
        using var child = System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(
            Environment.ProcessPath, mode)
        { UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true });
        string output = child.StandardOutput.ReadToEnd();
        child.WaitForExit();
        if (child.ExitCode != 0 || !output.Contains("PASS")) throw new Exception("Failed startup test " + mode);
        Console.Write(output);
    }

    static void TestXmlStartup()
    {
        var folder = Directory.CreateTempSubdirectory("EquipTrackXml");
        string config = Path.Combine(folder.FullName, "xml.config");
        File.WriteAllText(config, "<configuration><appSettings><add key='UseSqlDatabase' value='false'/></appSettings></configuration>");
        AppContext.SetData("APP_CONFIG_FILE", config);
        AppContext.SetData("EquipTrack.XmlDirectory", folder.FullName);
        if (RepositoryFactory.IsUsingSql) throw new Exception("Expected XML");
        string file = Path.Combine(folder.FullName, "equipment-data.xml");
        File.WriteAllText(file, "<invalid");
        string warning = "";
        EquipTrack.Program.PrepareData((message, title) => warning = title + " " + message);
        var copy = folder.GetFiles("equipment-data.xml.unreadable-*").Single();
        Check("T55 startup", warning.Contains("Saved data warning") && warning.Contains(copy.FullName)
            && File.ReadAllText(copy.FullName) == "<invalid" && RepositoryFactory.Users.GetAll().Count > 0);
        copy.Delete();
        File.Delete(file);
        File.Delete(config);
        folder.Delete();
    }

    static void Run(string master, string db, string connection)
    {
        using var server = new SqlConnection(master);
        server.Open();
        void Execute(string sql)
        {
            using var command = new SqlCommand(sql, server);
            command.ExecuteNonQuery();
        }

        Execute($"CREATE DATABASE [{db}]");
        try
        {

            string script = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Setup.sql")).Replace("EquipTrack", db);
            foreach (string batch in Regex.Split(script, @"(?im)^GO\s*$"))
                if (!string.IsNullOrWhiteSpace(batch)) Execute(batch);
            if (SqlConnectionFactory.ConnectionString != connection || !RepositoryFactory.IsUsingSql)
                throw new Exception("Test database unavailable. " + RepositoryFactory.StartupWarning);
            DatabaseSeeder.Seed();
            Workflows();
        }
        finally
        {
            SqlConnection.ClearAllPools();

            server.ChangeDatabase("master");
            Execute($"DROP DATABASE [{db}]");
        }
    }

    static string error;
    static void Check(string name, bool ok)
    {
        if (!ok) throw new Exception(name + " " + error);
        Console.WriteLine("PASS " + name);
        error = null;
    }

    static void Workflows()
    {
        var users = new UserManager();
        var admin = users.Authenticate("admin", "admin123", UserRole.Admin);
        var staff = users.Authenticate("staff", "staff123", UserRole.Staff);
        Check("T01 T02 roles", admin is Admin && staff is Staff);
        Check("T03", users.Authenticate("admin", "admin123", UserRole.Staff) == null);
        Session.SignIn(admin);
        Check("T04", !users.AddStaff("staff", "Test Person", "password", out error));
        Check("T05", !users.AddStaff("tester", "Test Person", "abc", out error));
        Check("Add staff", users.AddStaff("tester", "Test Person", "password", out error));
        int uid = users.GetStaff().Single(x => x.Username == "tester").UserId;
        Check("T06", users.SetActive(uid, false, out error) && users.Authenticate("tester", "password") == null);
        Check("T07", users.SetActive(uid, true, out error) && users.ResetPassword(uid, "updated123", out error)
            && users.Authenticate("tester", "password") == null && users.Authenticate("tester", "updated123") != null);
        var policies = new PolicyManager();
        Check("T08 policy", policies.Save(new Policy { DefaultBorrowingLimit = 4, DefaultLoanDays = 7, PenaltyPerDay = 10 }, out error)
            && policies.Get().DefaultBorrowingLimit == 4);
        Session.Clear();
        Check("T09 session", !Session.IsSignedIn && !Session.IsAdmin);
        Session.SignIn(admin);
        var borrowers = new BorrowerManager();
        var b = new Borrower { BorrowerCode = borrowers.NextBorrowerCode(), DepartmentOrClass = BorrowerManager.Departments[0], BorrowingLimit = 1 };
        Check("T11", !borrowers.Save(b, out error));
        b.FullName = "Test, Jane, Doe";
        Check("T10", borrowers.Save(b, out error));
        int bid = borrowers.GetAll().Single(x => x.BorrowerCode == b.BorrowerCode).BorrowerId;
        b.BorrowerId = 0;
        Check("T12", !borrowers.Save(b, out error));
        Check("T13", !borrowers.Suspend(bid, "", out error));
        Check("T14", borrowers.Suspend(bid, "audit", out error) && !borrowers.GetById(bid).IsEligible && borrowers.GetById(bid).SuspendedAt.HasValue);
        var departmentList = new DepartmentManager();
        string usedDepartment = borrowers.GetById(bid).DepartmentOrClass;
        Check("Department add", departmentList.Add("  Test   Class 9 ", out error) && departmentList.GetNames().Contains("Test Class 9")
            && BorrowerManager.Departments.Contains("Test Class 9"));
        Check("Department duplicate", !departmentList.Add("test class 9", out error) && !departmentList.Add("   ", out error));
        Check("Department in use is kept", !departmentList.Remove(departmentList.GetAll().Single(x => x.Name == usedDepartment).DepartmentId, out error)
            && departmentList.GetNames().Contains(usedDepartment));
        Check("Department remove", departmentList.Remove(departmentList.GetAll().Single(x => x.Name == "Test Class 9").DepartmentId, out error)
            && !BorrowerManager.Departments.Contains("Test Class 9"));
        var stock = new EquipmentManager();
        var categories = new EquipmentCategoryManager();
        var category = new EquipmentCategory { Name = "Test category" };
        Check("T18", categories.Save(category, out error) && categories.GetSelectable().Any(x => x.Name == category.Name));
        Check("T19", !categories.Save(new EquipmentCategory { Name = category.Name }, out error));
        var locations = new LocationManager();
        var loc = locations.GetAll().First();
        var asset = new Equipment { AssetTag = "TEST-001", Name = "Test stock", CategoryId = category.EquipmentCategoryId, LocationId = loc.LocationId, Quantity = 7 };
        Check("T22", !stock.SaveEquipment(asset, true, "", out error));
        Check("Acquisition", stock.SaveEquipment(asset, true, "test", out error));
        int id = asset.EquipmentId;
        Check("T23", !stock.SaveEquipment(new Equipment { AssetTag = asset.AssetTag, Name = asset.Name, CategoryId = asset.CategoryId, LocationId = loc.LocationId }, true, "test", out error));
        loc.Name = "Test site";
        Check("T20", locations.Save(loc, out error) && stock.GetById(id).StorageLocation == loc.Name);
        Check("T21", categories.SetActive(asset.CategoryId, false, out error) && !categories.GetSelectable().Any(x => x.Name == category.Name)
            && stock.GetById(id).Category == category.Name);
        int next = locations.GetAll().First(x => x.LocationId != loc.LocationId).LocationId;
        Check("T24", stock.Transfer(id, next, "move", out error) && stock.GetById(id).LocationId == next);
        Check("T25", !stock.AdjustQuantity(id, -7, "test", out error));
        Check("T26", stock.WriteOff(id, 2, "test", out error) && stock.GetById(id).Quantity == 5);
        Check("T29", !stock.Retire(id, "", out error));
        asset = stock.GetById(id);
        asset.Condition = EquipmentCondition.Fair;
        Check("T30", stock.SaveEquipment(asset, false, "wear", out error) && stock.GetById(id).Condition == EquipmentCondition.Fair);
        int Units(EquipmentStatus status) => stock.Search("TEST-001", asset.Category, asset.StorageLocation, status).Sum(x => x.Quantity);
        Check("T31", Units(EquipmentStatus.Available) == 5);
        Check("Only staff and admin can sign in", Enum.GetNames<UserRole>().Order().SequenceEqual(new[] { "Admin", "Staff" })
            && users.Authenticate(b.BorrowerCode, "sample123") == null);
        var loans = new CheckoutManager();
        var lines = new[] { new CheckoutLine { EquipmentId = id, Quantity = 2 } };
        var today = DateTime.Today;
        bool Issue(out Checkout loan) => loans.CompleteCheckout(bid, lines, today, today, null, out loan, out error);
        Check("T15", !Issue(out _));
        Check("T16", borrowers.Reinstate(bid, "cleared", out error) && borrowers.StandingHistory(borrowers.GetById(bid)).Any(x => x.Contains("audit")) && borrowers.StandingHistory(borrowers.GetById(bid)).Any(x => x.Contains("cleared")));
        var reservations = new ReservationManager();
        Reservation Booking(int who) => new Reservation { BorrowerId = who, EquipmentId = id, PickupDate = today, ReturnDate = today, Quantity = 5 };
        var hold = Booking(bid);
        hold.PickupDate = today.AddDays(1);
        Check("T33", !reservations.Save(hold, false, out _, out error));
        hold.ReturnDate = hold.PickupDate;
        Check("Future booking", reservations.Save(hold, false, out _, out error) && Units(EquipmentStatus.Available) == 5);
        Check("Protect future commitments", !stock.AdjustQuantity(id, -1, "test", out error) && !stock.Retire(id, "test", out error) && !stock.WriteOff(id, 1, "test", out error));
        Check("Cancel future", reservations.Cancel(hold.ReservationId, out error));
        Session.SignIn(staff);
        hold = Booking(bid);
        Check("T32", reservations.Save(hold, false, out _, out error) && Units(EquipmentStatus.Reserved) == 5 && Units(EquipmentStatus.Available) == 0);
        Check("Duplicate", !reservations.Save(Booking(bid), false, out _, out error));
        var waiting = Booking(borrowers.GetAll().First(x => x.BorrowerId != bid && x.IsEligible).BorrowerId);
        Check("T34", reservations.Save(waiting, true, out _, out error) && reservations.Cancel(hold.ReservationId, out error)
            && reservations.Confirm(waiting.ReservationId, out error)
            && loans.Validate(waiting.BorrowerId, new[] { new CheckoutLine { EquipmentId = id, Quantity = 5 } },
                today, today, waiting.ReservationId, out error)
            && reservations.Cancel(waiting.ReservationId, out error));
        Check("Partial checkout", Issue(out var loan) && Units(EquipmentStatus.Available) == 3 && Units(EquipmentStatus.CheckedOut) == 2);
        Check("T36", !Issue(out _));
        Session.SignIn(admin);
        Check("T28", !stock.Retire(id, "test", out error));
        var reports = new ReportManager();
        var filter = new ReportFilter { CategoryId = asset.CategoryId, LocationId = next, From = today, To = today };
        for (int i = 0; i < 8; i++) Check("T46 report " + i, reports.Build(i, filter).Headers.Length > 0);
        var total = reports.Build(0, filter).Rows.Last();
        Check("T47 T49 filtered quantities", total[1] == "1" && total[2] == "5" && total[3] == "3" && total[5] == "2"
            && reports.Build(4, filter).Rows.Single()[4] == "2");
        var returns = new ReturnManager();
        var line = new ReturnLine { EquipmentId = id, Condition = EquipmentCondition.Good };
        bool Return(Checkout c) => returns.RecordReturn(c.CheckoutId, today, new[] { line }, "test", null, out _, out error);
        Check("T37", Return(loan) && Units(EquipmentStatus.Available) == 5);
        lines[0].Quantity = 5;
        Check("T35", Issue(out loan) && Units(EquipmentStatus.CheckedOut) == 5);
        line.Condition = EquipmentCondition.Damaged;
        line.NewStatus = EquipmentStatus.UnderMaintenance;
        var work = new MaintenanceManager();
        Check("T38", Return(loan) && Units(EquipmentStatus.UnderMaintenance) == 5 && work.GetAll().Any(x => x.EquipmentId == id));
        var job = work.GetAll().First(x => x.EquipmentId == id);
        var other = new MaintenanceRequest { EquipmentId = id, IssueDescription = "inspection" };
        Check("T39", work.Create(other, out error) && !Issue(out _));
        Check("T44", work.UpdateStatus(other.MaintenanceRequestId, MaintenanceStatus.Cancelled, other, out error) && Units(EquipmentStatus.UnderMaintenance) == 5);
        bool Move(MaintenanceStatus s) => work.UpdateStatus(job.MaintenanceRequestId, s, job, out error);
        Check("T40", !Move(MaintenanceStatus.Completed));
        job.ScheduledDate = today;
        job.AssignedTechnician = "Tester";
        Check("T53", Move(MaintenanceStatus.Scheduled) && reports.ScheduledMaintenance().Any(x => x.EquipmentId == id));
        Check("Start", Move(MaintenanceStatus.InProgress));
        Check("T42", !Move(MaintenanceStatus.Completed));
        job.WorkPerformed = "Repaired";
        job.Cost = 50;
        Check("T41", Move(MaintenanceStatus.Completed) && Units(EquipmentStatus.Available) == 5);
        Check("T45", work.RecordsFor(id).Single().Cost == 50);
        hold = Booking(bid);
        var repair = new MaintenanceRequest { EquipmentId = id, IssueDescription = "inspection" };
        Check("T43", reservations.Save(hold, false, out _, out error) && work.Create(repair, out error)
            && work.UpdateStatus(repair.MaintenanceRequestId, MaintenanceStatus.Cancelled, repair, out error)
            && Units(EquipmentStatus.Reserved) == 5 && reservations.Cancel(hold.ReservationId, out error));
        var pending = Booking(bid);
        using (var form = new ReservationForm())
            Check("Review button", form.Controls.Find("btnRequestReview", true).Length == 1);
        Check("Pending hold", reservations.Save(pending, false, out _, out error, pending: true)
            && pending.Status == ReservationStatus.Pending && reports.ReservationsForReview() > 0
            && Units(EquipmentStatus.Reserved) == 5 && !Issue(out _));
        Check("Decline releases units", reservations.Decline(pending.ReservationId, out error)
            && Units(EquipmentStatus.Available) == 5);
        pending = Booking(bid);
        Check("Approval", reservations.Save(pending, false, out _, out error, true)
            && reservations.Confirm(pending.ReservationId, out error));
        pending.Quantity = 3;
        Check("Edit reservation", reservations.Save(pending, false, out _, out error)
            && Units(EquipmentStatus.Reserved) == 3 && reservations.Cancel(pending.ReservationId, out error));
        var events = EquipmentHistoryManager.GetByEquipment(id);
        Check("Reservation and custody history", new[] { "Reservation created", "Reservation edited",
            "Reservation Confirmed", "Reservation Declined", "Reservation Cancelled", "Custody issued", "Custody return" }
            .All(action => events.Any(x => x.ChangeType == action && x.UserId > 0)));
        var future = new MaintenanceRequest { EquipmentId = id, IssueDescription = "inspection", ScheduledDate = today.AddDays(2) };
        Check("Future maintenance available before start", work.Create(future, out error)
            && Units(EquipmentStatus.Available) == 5 && loans.ValidateItem(stock.GetById(id), 5, today, today.AddDays(1), 0, out error));
        Check("Maintenance boundary", !loans.ValidateItem(stock.GetById(id), 1, today, future.ScheduledDate.Value, 0, out error)
            && reservations.FreeUnits(stock.GetById(id), today.AddDays(2), today.AddDays(4), 0, out _) == 0);
        Check("End future maintenance", work.UpdateStatus(future.MaintenanceRequestId, MaintenanceStatus.Cancelled, future, out error));
        Check("Start staggered checkout", loans.CompleteCheckout(bid, lines, today.AddDays(-2), today, null, out loan, out error));
        List<ReturnLine> partial;
        using (var form = new ReturnForm())
        {
            Check("Open staggered checkout", form.LoadCheckout(loan.CheckoutId));
            var grid = (DataGridView)form.Controls.Find("dgvChecklist", true).Single();
            grid.Rows[2].Cells["StillOut"].Value = true;
            partial = (List<ReturnLine>)typeof(ReturnForm).GetMethod("ReadLines", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(form, null);
            Check("Defer third unit", partial.Single(l => l.StillOut).UnitNumber == 3);
        }
        Check("Four in and one still out", returns.RecordReturn(loan.CheckoutId, today.AddDays(-1), partial, "", null, out _, out error)
            && Units(EquipmentStatus.Available) == 4 && Units(EquipmentStatus.CheckedOut) == 1
            && RepositoryFactory.Checkouts.GetById(loan.CheckoutId).Items.Single().Quantity == 5);
        Check("Reject repeated submission", !returns.RecordReturn(loan.CheckoutId, today, partial, "", null, out _, out error));
        using (var form = new ReturnForm())
        {
            Check("Reload partial", form.LoadCheckout(loan.CheckoutId));
            var remaining = (List<ReturnLine>)typeof(ReturnForm).GetMethod("ReadLines", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(form, null);
            Check("Finish partial", remaining.Single().UnitNumber == 3 &&
                returns.RecordReturn(loan.CheckoutId, today, remaining, "", null, out _, out error)
                && RepositoryFactory.Returns.GetAll().Count(r => r.CheckoutId == loan.CheckoutId) == 2
                && Units(EquipmentStatus.Available) == 5);
        }
        var earlier = new ReportFilter { CategoryId = asset.CategoryId, From = today.AddDays(-2), To = today.AddDays(-1) };
        Check("Staggered unit-days", reports.Build(4, earlier).Rows.Single()[4] == "10" && reports.Build(4, filter).Rows.Single()[4] == "8");
        Check("Issue mixed lot", Issue(out loan));
        List<ReturnLine> mixed;
        using (var form = new ReturnForm())
        {
            Check("Mixed lot loaded", form.LoadCheckout(loan.CheckoutId));
            var grid = (DataGridView)form.Controls.Find("dgvChecklist", true).Single();
            Check("Five independent checklist rows", grid.Rows.Count == 5);
            grid.Rows[0].Cells[3].Value = EquipmentCondition.Damaged;
            grid.Rows[1].Cells[4].Value = true;
            mixed = (List<ReturnLine>)typeof(ReturnForm).GetMethod("ReadLines", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(form, null);
        }
        Check("Reject incomplete return", !returns.Validate(loan, today, mixed.Skip(1).ToList(), "notes", out error));
        Check("Mixed return", returns.RecordReturn(loan.CheckoutId, today, mixed, "One cracked, one lost", null, out _, out error));
        var saved = RepositoryFactory.Returns.GetAll().Single(r => r.CheckoutId == loan.CheckoutId);
        Check("Persist per-unit outcomes", saved.Items.Count == 5 && saved.Items.Select(x => x.UnitNumber).Distinct().Count() == 5
            && saved.Items.Single(x => x.UnitNumber == 1).ConditionAtReturn == EquipmentCondition.Damaged
            && saved.Items.Single(x => x.UnitNumber == 2).Missing && saved.ReceiptText.Contains("Unit 2 of 5"));
        Check("Mixed capacity", stock.GetById(id).Quantity == 4 && Units(EquipmentStatus.Available) == 3
            && Units(EquipmentStatus.UnderMaintenance) == 1 && loans.ValidateItem(stock.GetById(id), 3, today, today, 0, out error)
            && !loans.ValidateItem(stock.GetById(id), 4, today, today, 0, out error));
        job = work.GetAll().Single(j => j.EquipmentId == id && j.Status == MaintenanceStatus.Reported);
        job.ScheduledDate = today.AddDays(2);
        job.AssignedTechnician = "Tester";
        job.WorkPerformed = "Repaired";
        Check("Damaged unit held until repaired", job.AffectedUnits == 1 && Move(MaintenanceStatus.Scheduled)
            && Units(EquipmentStatus.Available) == 3 && Move(MaintenanceStatus.InProgress)
            && Move(MaintenanceStatus.Completed) && Units(EquipmentStatus.Available) == 4);
        Check("Issue five for loss", stock.AdjustQuantity(id, 1, "replace", out error) && Issue(out loan));
        var lostOne = Enumerable.Range(1, 5).Select(n => new ReturnLine { EquipmentId = id, UnitNumber = n,
            Condition = EquipmentCondition.Good, Missing = n == 5, NewStatus = n == 5 ? EquipmentStatus.Lost : EquipmentStatus.Available }).ToList();
        Check("Four returned, one lost", returns.RecordReturn(loan.CheckoutId, today, lostOne, "Unit 5 lost", null, out _, out error)
            && Units(EquipmentStatus.Available) == 4 && Units(EquipmentStatus.CheckedOut) == 0
            && RepositoryFactory.DamageReports.GetAll().Count(d => d.CheckoutId == loan.CheckoutId) == 1);
        Check("T27", stock.WriteOff(id, 4, "end", out error) && stock.GetById(id).Status == EquipmentStatus.Retired && !Issue(out _));
        SqlConnection.ClearAllPools();
        Check("Long standing history", borrowers.Suspend(bid, new string('Z', 600), out error) && borrowers.Reinstate(bid, "eligible", out error) && borrowers.StandingHistory(borrowers.GetById(bid)).Count == 4);
        Child("restart");
        Child("xml");
        Check("T54", stock.GetById(id).Status == EquipmentStatus.Retired);
        Check("T48", !new ReportFilter { From = today, To = today.AddDays(-1) }.ValidDates);
        Check("T47 excluded", reports.Build(7, new ReportFilter { From = today.AddDays(1) }).Rows.Count == 0);
        Check("T49 status", reports.Build(0, new ReportFilter { CategoryId = asset.CategoryId, Status = "Available" }).Rows.Count == 0);
        var history = EquipmentHistoryManager.GetByEquipment(id);
        Check("History", history.Any(x => x.Reason == "wear" && x.OldValue != x.NewValue) && history.Any(x => x.Reason == "move"));
        using (var form = new BorrowerForm())
            Check("T08 form", ((NumericUpDown)form.Controls.Find("numLimit", true).Single()).Value == 4);
        using (var login = new LoginForm())
        {
            var fields = new[] { "txtUsername", "txtPassword" }.Select(x => login.Controls.Find(x, true).Single()).ToArray();
            foreach (var field in fields) field.Text = "sample";
            login.Opacity = 0;
            login.ShowInTaskbar = false;
            login.ReturnToLogin();
            Check("T09 window", login.Visible);
            Check("T09 credentials", fields.All(x => x.Text == ""));
        }
        // The connection guard in Main restricts this fixture to our new GUID database.
        DemoData.Reseed(null);
        var reminderPolicy = policies.Get();
        reminderPolicy.GraceDays = 2;
        reminderPolicy.ReminderIntervalDays = 4;
        Check("Reminder policy", policies.Save(reminderPolicy, out error) && policies.Get().ReminderIntervalDays == 4);
        var late = reports.OverdueCheckouts().Single(c => c.OverdueDays() == 1);
        Check("Calendar overdue within grace period", returns.OverdueCheckouts().Any(c => c.CheckoutId == late.CheckoutId)
            && returns.OverdueDays(late, today) == 1 && returns.Penalty(late, today) == 0
            && returns.Penalty(late, today.AddDays(2)) == reminderPolicy.PenaltyPerDay);
        Check("Next reminder", returns.NextReminder(late) == today && returns.RecordReminder(late.CheckoutId, "Called", out error)
            && returns.NextReminder(late) == today.AddDays(4));
        using (var usersForm = new UsersForm())
            Check("Admin reminder field", ((NumericUpDown)usersForm.Controls.Find("numReminderInterval", true).Single()).Value == 4);
        using (var overdueForm = new OverdueForm { ShowInTaskbar = false, Opacity = 0 })
        {
            overdueForm.Show();
            Application.DoEvents();
            var grid = (DataGridView)overdueForm.Controls.Find("grid", true).Single();
            Check("Reminder dates visible", grid.Rows.Cast<DataGridViewRow>().Any(r =>
                Convert.ToString(r.Cells["NextReminder"].Value) == today.AddDays(4).ToShortDateString()));
        }
        var sample = borrowers.GetAll().Single(x => x.BorrowerCode == "BRW-1003");
        Check("T17", borrowers.CheckoutHistory(sample.BorrowerId).Count > 0 && borrowers.UnresolvedDamage(sample.BorrowerId).Count > 0);
        foreach (var user in new[] { admin, staff })
        {
            Session.SignIn(user);
            using var equipment = new EquipmentForm { Opacity = 0, ShowInTaskbar = false };
            equipment.Show();
            Check("T02 inventory controls " + user.Role, new[] { "btnAddEquipment", "btnStockAdjust", "btnEditItem", "btnRetire",
                "btnTransfer", "btnWriteOff", "btnCategories", "btnLocations" }.All(name =>
                    equipment.Controls.Find(name, true).Single().Visible == Session.IsAdmin));
            equipment.Hide();
            using var dashboard = new DashboardForm();
            Check("T01 T02 navigation " + user.Role, new[] { "Users", "Locations", "Categories" }.All(x =>
                dashboard.Controls.Find("btnNav" + x, true).Any() == Session.IsAdmin));
            Check("T52", dashboard.Controls.Find("lblStatNum2", true).Single().Text == "2");
        }
        using (var form = new ReportsForm())
        {
            var combo = (ComboBox)form.Controls.Find("cmbReport", true).Single();
            var grid = (DataGridView)form.Controls.Find("dgvReport", true).Single();
            for (int i = 7; i >= 0; i--)
            {
                combo.SelectedIndex = i;
                Check("T46 grid " + i, grid.Columns.Count > 0 && grid.Rows.Count > 0);
            }
            combo.SelectedIndex = 4;
            var from = (DateTimePicker)form.Controls.Find("dtpFrom", true).Single();
            var to = (DateTimePicker)form.Controls.Find("dtpTo", true).Single();
            to.Checked = from.Checked = true;
            from.Value = today.AddDays(1);
            Check("T48 inline warning", grid.Rows.Count == 0 && form.Controls.Find("lblSummary", true).Single().Text.Contains("on or before"));
            combo.SelectedIndex = 0;
            ((ComboBox)form.Controls.Find("cmbStatus", true).Single()).SelectedIndex = 1;
            var flags = BindingFlags.NonPublic | BindingFlags.Instance;
            var table = (ReportTable)typeof(ReportsForm).GetField("current", flags).GetValue(form);
            string csv = Path.GetTempFileName();
            try
            {
                ReportsForm.SaveCsv(table, csv);
                using var parser = new Microsoft.VisualBasic.FileIO.TextFieldParser(csv);
                parser.SetDelimiters(",");
                Check("T50 headers", parser.ReadFields().SequenceEqual(table.Headers));
                foreach (DataGridViewRow row in grid.Rows)
                    if (!row.IsNewRow) Check("T50 row", parser.ReadFields().SequenceEqual(row.Cells.Cast<DataGridViewCell>().Select(c => c.Value?.ToString() ?? "")));
                Check("T50 EOF", parser.EndOfData);
            }
            finally { File.Delete(csv); }
            using var page = new Bitmap(1200, 1000);
            using var graphics = Graphics.FromImage(page);
            graphics.Clear(Color.White);
            var args = new PrintPageEventArgs(graphics, new Rectangle(50, 50, 1100, 900), new Rectangle(0, 0, 1200, 1000), new PageSettings());
            typeof(ReportsForm).GetMethod("PrintPage", flags).Invoke(form, new object[] { form, args });
            page.Save(Path.Combine(AppContext.BaseDirectory, "PrintTest.png"), System.Drawing.Imaging.ImageFormat.Png);
            Check("T51", table.Summary.Contains("Filter") && (int)typeof(ReportsForm).GetField("printRowIndex", flags).GetValue(form) == table.Rows.Count);
        }
        var folder = Directory.CreateTempSubdirectory("EquipTrackTest");
        string file = Path.Combine(folder.FullName, "test.xml");
        File.WriteAllText(file, "<invalid");
        var result = SnapshotReader.Read(file, out string warning);
        var copy = folder.GetFiles("test.xml.unreadable-*").Single();
        Check("T55", result == null && warning.Contains(copy.FullName) && File.ReadAllText(copy.FullName) == "<invalid");
        copy.Delete();
        File.Delete(file);
        folder.Delete();
    }
}
