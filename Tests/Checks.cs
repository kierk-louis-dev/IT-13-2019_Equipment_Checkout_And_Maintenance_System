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
        Session.SignIn(new UserManager().Authenticate("admin", "admin123", UserRole.Admin));
        var camera = new EquipmentManager().FindByAssetTag("CAM-001");
        var batch = new Acquisition { Quantity = 2, PurchaseDate = DateTime.Today, UnitCost = 200, Serials = new[] { "XML01" } };
        Check("Purchase XML", AcquisitionManager.Receive(camera, batch, false, out error) &&
            SnapshotReader.Read(file, out _).Acquisitions.Last().Serials[0] == "XML01");
        int borrower = RepositoryFactory.Borrowers.GetAll().First(b => b.IsEligible).BorrowerId;
        var pick = new CheckoutLine { EquipmentId = camera.EquipmentId, UnitNumbers = new[] { 2 } };
        Check("Permanent XML issue", new CheckoutManager().CompleteCheckout(borrower, new[] { pick }, DateTime.Today,
            DateTime.Today, null, out var loan, out error) &&
            SnapshotReader.Read(file, out _).Checkouts.Last().Items.Single().UnitNumbers.Single() == 2);
        var damaged = new ReturnLine { EquipmentId = camera.EquipmentId, UnitNumber = 1, Condition = EquipmentCondition.Damaged,
            NewStatus = EquipmentStatus.UnderMaintenance };
        Check("Permanent XML damaged return", new ReturnManager().RecordReturn(loan.CheckoutId, DateTime.Today,
            new[] { damaged }, "Lens damage", null, out _, out error) &&
            SnapshotReader.Read(file, out _).MaintenanceRequests.Last().UnitNumbers.Single() == 2);
        var operatorUser = RepositoryFactory.Users.GetAll().OfType<Staff>().First();
        Session.SignIn(operatorUser);
        camera = new EquipmentManager().FindByAssetTag("CAM-001");
        Check("Staff XML detail history", new EquipmentManager().UpdateDetails(camera, "XML staff update",
            camera.Condition, null, false, "Catalog check", out error) &&
            SnapshotReader.Read(file, out _).History.Any(h => h.EquipmentId == camera.EquipmentId &&
                h.NewValue == "XML staff update" && h.ChangeType == "Description" && h.UserId == operatorUser.UserId));
        Session.Clear();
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
            var history = RepositoryFactory.EquipmentHistory.GetAll();
            Check("History for all assets", RepositoryFactory.Equipment.GetAll().All(e =>
                history.Count(h => h.EquipmentId == e.EquipmentId && h.ChangeType == "Inventory snapshot") == 1));
            Execute(Regex.Split(script, @"(?im)^GO\s*$").Single(batch => batch.Contains("-- This is the inventory observed")));
            Check("History migration repeat", RepositoryFactory.EquipmentHistory.GetAll().Count == history.Count);
            Workflows();
            Session.SignIn(new UserManager().Authenticate("admin", "admin123", UserRole.Admin));
            PurchaseChecks();
            StaffEquipmentChecks();
            Execute("IF EXISTS (SELECT 1 FROM Equipment e WHERE Quantity <> (SELECT COUNT(*) FROM EquipmentUnit u WHERE u.EquipmentId=e.EquipmentId AND u.StockState='Active')) THROW 50003, 'Stock mismatch', 1;");
            bool protectedStock = false;
            try { Execute("UPDATE Equipment SET Quantity=Quantity+1 WHERE AssetTag='MIC-021'"); }
            catch (SqlException ex) when (ex.Number == 50002) { protectedStock = true; }
            Check("Unit stock protected in SQL", protectedStock);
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

    static void StaffEquipmentChecks()
    {
        var staff = new UserManager().Authenticate("staff", "staff123", UserRole.Staff);
        Check("Staff test account", staff != null);
        Session.SignIn(staff);
        var manager = new EquipmentManager();
        var item = manager.FindByAssetTag("MIC-021");
        int id = item.EquipmentId;
        var dest = new LocationManager().GetSelectable().First(l => l.LocationId != item.LocationId);
        var count = EquipmentHistoryManager.GetByEquipment(id).Count;
        Check("Staff inventory restrictions", !manager.SaveEquipment(item, false, "edit", out error)
            && !manager.SaveEquipment(item, true, "purchase", out error)
            && !AcquisitionManager.Receive(item, new Acquisition(), false, out error)
            && !manager.AdjustQuantity(id, 1, "count", out error) && !manager.Retire(id, "retire", out error)
            && !manager.WriteOff(id, 1, "remove", out error) && !new LocationManager().Save(dest, out error)
            && !new EquipmentCategoryManager().Save(new EquipmentCategory { Name = "Blocked" }, out error)
            && !manager.UpdateDetails(item, "test", EquipmentCondition.Damaged, null, false, "change", out error)
            && !manager.Transfer(id, dest.LocationId, "", out error)
            && EquipmentHistoryManager.GetByEquipment(id).Count == count);
        using var image = new System.Drawing.Bitmap(8, 8);
        Check("Staff detail and photo update", manager.UpdateDetails(item, "Staff description", item.Condition, image, false, "Catalog check", out error));
        var saved = manager.GetById(id);
        Check("Staff saved photo", saved.Description == "Staff description" && File.Exists(saved.PhotoPath)
            && saved.Quantity == item.Quantity && saved.Cost == item.Cost && saved.AssetTag == item.AssetTag);
        try
        {
            Check("Staff stale edit rejected", !manager.UpdateDetails(item, "stale", item.Condition, null, false, "", out error));
            Check("Staff remove photo", manager.UpdateDetails(saved, saved.Description, saved.Condition, null, true, "Replace", out error)
                && manager.GetById(id).PhotoPath == null);
        }
        finally { File.Delete(saved.PhotoPath); }
        Check("Staff transfer", manager.Transfer(id, dest.LocationId, "Move to lab", out error) && manager.GetById(id).LocationId == dest.LocationId);
        var maintenance = new MaintenanceManager();
        Check("Staff report damage", maintenance.ReportDamage(id, new[] { 1 }, "Cracked case", out error) &&
            !UnitTracking.Available(id, DateTime.Today).Any(u => u.Number == 1) &&
            !maintenance.ReportDamage(id, new[] { 1 }, "duplicate", out error));
        var report = WorkflowData.DamageReports.GetAll().Single(d => d.EquipmentId == id && !d.CheckoutId.HasValue);
        Check("Staff damage linked to unit", report.Description.Contains("MIC-021-001"));
        Check("Staff review history", new ReturnManager().StartReview(report.DamageReportId, out error) &&
            EquipmentHistoryManager.GetByEquipment(id).Any(h => h.ChangeType == "Damage review #" + report.DamageReportId &&
                h.OldValue == ReturnManager.Open && h.NewValue == ReturnManager.UnderReview && h.UserId == staff.UserId));
        var log = EquipmentHistoryManager.GetByEquipment(id).Where(h => h.UserId == staff.UserId).ToList();
        Check("Staff attributed history", log.Any(h => h.ChangeType == "Description" && h.NewValue == saved.Description && h.Reason == "Catalog check")
            && log.Count(h => h.ChangeType == "Photo") == 2 &&
            log.Any(h => h.ChangeType == "Location" && h.OldValue == item.StorageLocation && h.NewValue == dest.Name && h.Reason == "Move to lab") &&
            log.Any(h => h.ChangeType == "Damage reported" && h.NewValue.Contains("MIC-021-001") && h.Reason == "Cracked case") &&
            log.Any(h => h.ChangeType == "Work order") && log.All(h => h.ChangedAt != default));
        Session.Clear();
        Check("Staff signed out blocked", !manager.Transfer(id, item.LocationId, "move", out error)
            && !manager.UpdateDetails(saved, "invalid", saved.Condition, null, false, "", out error)
            && !maintenance.ReportDamage(id, new[] { 1 }, "invalid", out error));
    }

    static void PurchaseChecks()
    {
        var stock = new EquipmentManager();
        var catalog = stock.GetAll();
        var laptop = catalog.First(e => e.AssetTag == "LAP-014");
        Check("Purchase search by model", AcquisitionManager.Search(catalog, "Dell 5420 laptop").Any(e => e.EquipmentId == laptop.EquipmentId));
        var candidate = new Equipment { Name = "Lab computer", CategoryId = laptop.CategoryId, Brand = "TestCo",
            Model = "N-100", LocationId = laptop.LocationId };
        Acquisition Batch(params string[] ids) => new Acquisition { Quantity = 2, PurchaseDate = DateTime.Today,
            UnitCost = 125, Supplier = "Demo", Serials = ids };
        var first = Batch("SN01", "SN02");
        Check("Purchase new model", AcquisitionManager.Receive(candidate, first, false, out error));
        var item = stock.GetById(first.EquipmentId);
        Check("Purchase automatic tag", item.AssetTag == AcquisitionManager.NextTag(catalog, laptop.Category));
        candidate.Model = "n 100";
        Check("Purchase duplicate blocked", !AcquisitionManager.Receive(candidate, Batch(), false, out error));
        Check("Purchase duplicate serial blocked", !AcquisitionManager.Receive(item, Batch("sn01"), false, out error) && stock.GetById(item.EquipmentId).Quantity == 2);
        var second = Batch("SN03");
        second.UnitCost = 130;
        Check("Purchase existing model", AcquisitionManager.Receive(item, second, false, out error));
        var batches = AcquisitionManager.History(item);
        Check("Purchase history", batches.Count == 2 && batches[0].UnitCost == 125 && batches[1].FirstUnit == 3 &&
            batches[1].Serials[0] == "SN03" && batches[1].Serials[1] == null && stock.GetById(item.EquipmentId).Quantity == 4);
        Check("Unit stale correction refused", !stock.AdjustQuantity(item.EquipmentId, 1, "stale", out error, null, 2));
        Check("Unit correction removes selected ID", stock.AdjustQuantity(item.EquipmentId, -1, "duplicate", out error, new[] { 2 }) &&
            stock.GetById(item.EquipmentId).Quantity == 3 && !UnitStock.Active(item.EquipmentId).Any(u => u.Number == 2));
        Check("Unit correction creates new IDs", stock.AdjustQuantity(item.EquipmentId, 2, "found", out error) &&
            stock.GetById(item.EquipmentId).Quantity == 5 && UnitStock.Active(item.EquipmentId).Max(u => u.Number) == 6);
        Check("Unit write-off keeps history", stock.WriteOff(item.EquipmentId, 1, "broken", out error, new[] { 1 }) &&
            stock.GetById(item.EquipmentId).Quantity == 4 && AcquisitionManager.History(item)[0].States[0] == "Written off");
        int id = item.EquipmentId;
        var day = DateTime.Today;
        var loans = new CheckoutManager();
        var repair = new MaintenanceManager();
        var borrower = RepositoryFactory.Borrowers.GetAll().First(b => b.BorrowerCode == "BRW-1002");
        CheckoutLine Pick(params int[] ids) => new CheckoutLine { EquipmentId = id, UnitNumbers = ids, Quantity = ids.Length };
        Check("Permanent IDs issue out of order", loans.CompleteCheckout(borrower.BorrowerId, new[] { Pick(6, 3) },
            day, day, null, out var issued, out error));
        Check("Permanent IDs cannot double issue", !loans.Validate(borrower.BorrowerId, new[] { Pick(3) }, day, day, null, out error)
            && !loans.Validate(borrower.BorrowerId, new[] { Pick(5, 5) }, day, day, null, out error));
        Check("Permanent ID protected from correction", !stock.AdjustQuantity(id, -1, "wrong", out error, new[] { 6 }));
        var order = new MaintenanceRequest { EquipmentId = id, IssueDescription = "Check battery", UnitNumbers = new[] { 3 } };
        Check("Permanent borrowed ID cannot enter repair", !repair.Create(order, out error));
        order.UnitNumbers = new[] { 5 };
        Check("Permanent repair only blocks chosen unit", repair.Create(order, out error) &&
            UnitTracking.Available(id, day).Single().Number == 4);
        var assessment = new[] {
            new ReturnLine { EquipmentId = id, UnitNumber = 1, StillOut = true },
            new ReturnLine { EquipmentId = id, UnitNumber = 2, Condition = EquipmentCondition.Damaged, NewStatus = EquipmentStatus.UnderMaintenance }
        };
        var returns = new ReturnManager();
        Check("Permanent partial return", returns.RecordReturn(issued.CheckoutId, day, assessment, "Cracked screen", null, out _, out error));
        Check("Permanent ID survives partial assessment", RepositoryFactory.Checkouts.GetActive().Single(c => c.CheckoutId == issued.CheckoutId)
            .Items.Single().StockNumbers().SequenceEqual(new[] { 6 }) &&
            repair.GetAll().Any(m => m.EquipmentId == id && m.UnitNumbers.SequenceEqual(new[] { 3 })) &&
            SqlDb.Query("SELECT UnitNumber FROM dbo.ReturnedUnit WHERE CheckoutId=@id", r => r.GetInt32(0),
                SqlDb.P("@id", issued.CheckoutId)).Single() == 3);
        Check("Permanent final return releases correct ID", returns.RecordReturn(issued.CheckoutId, day,
            new[] { new ReturnLine { EquipmentId = id, UnitNumber = 1 } }, "", null, out _, out error) &&
            UnitTracking.Available(id, day).Select(u => u.Number).SequenceEqual(new[] { 4, 6 }));
        using var history = new EquipmentHistoryForm(item.EquipmentId);
        Check("Permanent unit activity", ((DataGridView)history.Controls.Find("dgvUnitActivity", true).Single()).Rows.Count == 6);
        Check("Purchase history tabs", history.Controls.OfType<TabControl>().Single().TabCount == 4);
        using var purchase = new PurchaseForm { Opacity = 0, ShowInTaskbar = false };
        purchase.Show();
        var panels = purchase.Controls.OfType<Panel>().ToArray();
        var lookup = panels.Single(x => x.Visible);
        lookup.Controls.OfType<TextBox>().Single().Text = "TestCo N-100";
        lookup.Controls.OfType<Button>().Single(b => b.Text.StartsWith("Use")).PerformClick();
        Check("Purchase model locked", panels.Single(x => x.Visible).Controls.OfType<TextBox>().Any(t => t.Text == item.AssetTag && t.ReadOnly));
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
        var original = stock.GetById(id);
        var revision = stock.GetById(id);
        revision.Quantity = 9;
        revision.LocationId = next;
        Check("Edit requires reason", !stock.SaveEquipment(revision, false, "", out error, original));
        Check("Edit stock and location together", stock.SaveEquipment(revision, false, "delivery", out error, original)
            && stock.GetById(id).Quantity == 9 && stock.GetById(id).LocationId == next);
        Check("Edit logs both changes", EquipmentHistoryManager.GetByEquipment(id).Count(x => x.Reason == "delivery"
            && (x.ChangeType == "Quantity" || x.ChangeType == "Location")) == 2);
        Check("Reject stale stock edit", !stock.SaveEquipment(original, false, "stale", out error, original));
        Check("Restore test inventory", stock.SaveEquipment(original, false, "restore", out error, revision));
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
        using (var form = new CheckoutForm())
        {
            T Field<T>(string name) => (T)typeof(CheckoutForm).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(form);
            Field<TextBox>("search").Text = "TEST-001";
            var grid = Field<DataGridView>("inventory");
            Check("Walk-in respects tomorrow's hold", grid.Rows.Count == 0);
            Field<DateTimePicker>("dtpDueDate").Value = today;
            Check("Same-day walk-in frees stock", grid.Rows.Count == 1 && (int)grid.Rows[0].Cells[3].Value == 5);
            typeof(DataGridView).GetMethod("OnCellContentClick", BindingFlags.NonPublic | BindingFlags.Instance)
                .Invoke(grid, new object[] { new DataGridViewCellEventArgs(8, 0) });
            Check("Adding one reduces stock", (int)grid.Rows[0].Cells[3].Value == 4);
        }
        revision = stock.GetById(id);
        revision.Quantity = 4;
        revision.LocationId = loc.LocationId;
        Check("Reject combined edit against booking", !stock.SaveEquipment(revision, false, "recount", out error, stock.GetById(id))
            && stock.GetById(id).LocationId == next && stock.GetById(id).Quantity == 5);
        Check("Protect future commitments", !stock.AdjustQuantity(id, -1, "test", out error) && !stock.Retire(id, "test", out error) && !stock.WriteOff(id, 1, "test", out error));
        Check("Cancel future", reservations.Cancel(hold.ReservationId, out error));
        Session.SignIn(staff);
        hold = Booking(bid);
        Check("T32", reservations.Save(hold, false, out _, out error) && Units(EquipmentStatus.Reserved) == 5 && Units(EquipmentStatus.Available) == 0);
        using (var form = new CheckoutForm())
        {
            T Field<T>(string name) => (T)typeof(CheckoutForm).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(form);
            var grid = Field<DataGridView>("inventory");
            Field<TextBox>("search").Text = "TEST-001";
            Check("Walk-in hides fully reserved stock", Field<RadioButton>("walkIn").Checked && grid.Rows.Count == 0);
            Field<CheckBox>("availableOnly").Checked = false;
            Check("Show reservation breakdown", grid.Rows.Count == 1 && (int)grid.Rows[0].Cells[5].Value == 5);
            Check("Reservation shortcut fills checkout", form.LoadReservation(hold.ReservationId) &&
                Field<DataGridView>("dgvItems").Rows.Count == 1 && Field<Button>("btnConfirm").Enabled);
            Field<RadioButton>("walkIn").Checked = true;
            Check("Switching back clears reservation", !Field<Button>("btnConfirm").Enabled && grid.Rows.Count == 1);
        }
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
        using (var form = new MaintenanceForm())
        {
            var search = (TextBox)form.Controls.Find("txtSearch", true).Single();
            var orders = (DataGridView)form.Controls.Find("dgvWorkOrders", true).Single();
            search.Text = "TEST-001";
            Check("Maintenance search", orders.Rows.Count > 0 && !orders.Columns["Completed"].Visible);
            search.Text = "no such equipment xyz";
            Check("Empty order search disables update", orders.Rows.Count == 0 && !form.Controls.Find("btnUpdateStatus", true).Single().Enabled);
            ((ComboBox)form.Controls.Find("cmbOrderStatus", true).Single()).SelectedIndex = 1;
            search.Clear();
            Check("All orders includes service details", orders.Columns["Completed"].Visible && orders.Rows.Count > 0);
        }
        var job = work.GetAll().First(x => x.EquipmentId == id);
        var other = new MaintenanceRequest { EquipmentId = id, IssueDescription = "inspection" };
        Check("T39 prevent overlapping unit repairs", !work.Create(other, out error) && !Issue(out _));
        Check("T44 original repair still holds units", Units(EquipmentStatus.UnderMaintenance) == 5);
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
            Check("Direct reservation only", form.Controls.Find("btnRequestReview", true).Length == 0 &&
                form.Controls.Find("btnSubmit", true).Length == 1);
        // Simulate a pending record saved by an older version.
        pending.Status = ReservationStatus.Pending;
        pending.CreatedAt = DateTime.Now;
        WorkflowData.Reservations.Add(pending);
        Check("Pending hold", reports.ReservationsForReview() > 0
            && Units(EquipmentStatus.Reserved) == 5 && !Issue(out _));
        Check("Decline releases units", reservations.Decline(pending.ReservationId, out error)
            && Units(EquipmentStatus.Available) == 5);
        pending = Booking(bid);
        pending.Status = ReservationStatus.Pending;
        pending.CreatedAt = DateTime.Now;
        WorkflowData.Reservations.Add(pending);
        Check("Approval", reservations.Confirm(pending.ReservationId, out error));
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
            var pendingGrid = (DataGridView)form.Controls.Find("dgvOutstanding", true).Single();
            Check("Outstanding checkout listed", pendingGrid.Rows.Cast<DataGridViewRow>().Any(r => r.Cells[0].Value.ToString() == "#" + loan.CheckoutId));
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
        mixed.Single(l => l.Missing).LostStockNumber = loan.Items.Single().UnitNumbers[1];
        Check("Mixed return", returns.RecordReturn(loan.CheckoutId, today, mixed, "One cracked, one lost", null, out _, out error));
        var saved = RepositoryFactory.Returns.GetAll().Single(r => r.CheckoutId == loan.CheckoutId);
        Check("Persist per-unit outcomes", saved.Items.Count == 5 && saved.Items.Select(x => x.UnitNumber).Distinct().Count() == 5
            && saved.Items.Single(x => x.UnitNumber == 1).ConditionAtReturn == EquipmentCondition.Damaged
            && saved.Items.Single(x => x.UnitNumber == 2).Missing && saved.ReceiptText.Contains("Unit 2 of 5"));
        Check("Mixed capacity", stock.GetById(id).Quantity == 4 && Units(EquipmentStatus.Available) == 3
            && Units(EquipmentStatus.UnderMaintenance) == 1 && loans.ValidateItem(stock.GetById(id), 3, today, today, 0, out error)
            && !loans.ValidateItem(stock.GetById(id), 4, today, today, 0, out error));
        job = work.GetAll().Single(j => j.EquipmentId == id && j.Status == MaintenanceStatus.Reported);
        Check("Permanent damaged unit routed to maintenance", job.UnitNumbers.SequenceEqual(new[] { loan.Items.Single().UnitNumbers[0] }) &&
            !UnitTracking.Available(id, today).Any(u => u.Number == job.UnitNumbers[0]));
        job.ScheduledDate = today.AddDays(2);
        job.AssignedTechnician = "Tester";
        job.WorkPerformed = "Repaired";
        Check("Damaged unit held until repaired", job.AffectedUnits == 1 && Move(MaintenanceStatus.Scheduled)
            && Units(EquipmentStatus.Available) == 3 && Move(MaintenanceStatus.InProgress)
            && Move(MaintenanceStatus.Completed) && Units(EquipmentStatus.Available) == 4);
        Check("Issue five for loss", stock.AdjustQuantity(id, 1, "replace", out error) && Issue(out loan));
        var lostOne = Enumerable.Range(1, 5).Select(n => new ReturnLine { EquipmentId = id, UnitNumber = n,
            Condition = EquipmentCondition.Good, Missing = n == 5, NewStatus = n == 5 ? EquipmentStatus.Lost : EquipmentStatus.Available }).ToList();
        lostOne.Single(l => l.Missing).LostStockNumber = loan.Items.Single().UnitNumbers[4];
        Check("Four returned, one lost", returns.RecordReturn(loan.CheckoutId, today, lostOne, "Unit 5 lost", null, out _, out error)
            && Units(EquipmentStatus.Available) == 4 && Units(EquipmentStatus.CheckedOut) == 0
            && RepositoryFactory.DamageReports.GetAll().Count(d => d.CheckoutId == loan.CheckoutId) == 1);
        Check("T27", stock.WriteOff(id, 4, "end", out error) && stock.GetById(id).Status == EquipmentStatus.Retired && stock.GetById(id).Quantity == 0 && !Issue(out _));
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
        {
            form.Controls.Find("txtSearch", true).Single().Text = "BRW-1002";
            var list = (DataGridView)form.Controls.Find("grid", true).Single();
            Check("Borrower search", list.Rows.Cast<DataGridViewRow>().Count(r => r.Visible) == 1);
            Check("T08 form", ((NumericUpDown)form.Controls.Find("numLimit", true).Single()).Value == 4);
        }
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
            Check("T02 inventory controls " + user.Role, new[] { "btnAddEquipment", "btnMoreActions" }.All(name =>
                    equipment.Controls.Find(name, true).Single().Visible == Session.IsAdmin));
            Check("Staff equipment actions " + user.Role, equipment.Controls.Find("btnEditItem", true).Single().Visible &&
                (Session.IsAdmin || new[] { "btnStaffTransfer", "btnReportDamage" }.All(name => equipment.Controls.Find(name, true).Single().Visible)));
            {
                equipment.Controls.Find("txtSearch", true).Single().Text = "MIC-021";
                var before = stock.FindByAssetTag("MIC-021");
                bool editorOk = false;
                equipment.BeginInvoke(new Action(() =>
                {
                    var editor = Application.OpenForms.Cast<Form>().FirstOrDefault(f => f.Modal);
                    if (editor == null) return;
                    try
                    {
                        var tabs = editor.Controls.OfType<TabControl>().Single();
                        editorOk = tabs.TabCount == 3 && editor.Controls.Find("numTotalStock", true).Length == 0 &&
                            editor.Controls.Find("cmbEditCondition", true).Single().Enabled == Session.IsAdmin &&
                            !((TextBox)editor.Controls.Find("txtEditDescription", true).Single()).ReadOnly;
                    }
                    finally { editor.Close(); }
                }));
                ((Button)equipment.Controls.Find("btnEditItem", true).Single()).PerformClick();
                Check("Equipment editor has no direct stock field", editorOk && stock.GetById(before.EquipmentId).Quantity == before.Quantity);
            }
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
