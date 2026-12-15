using System;
using System.Linq;
using System.Collections.Generic;
using EquipTrack.Models;
using EquipTrack.Repositories;

namespace EquipTrack.Services
{
    /// <summary>
    /// Sample records for demonstrations. All dates are relative to today, so re-seed on the day of the demo.
    /// Works with both SQL Server and the XML file.
    /// </summary>
    public static class DemoData
    {
        public static void RemoveAll()
        {
            RepositoryFactory.RunInTransaction(() =>
            {
                RepositoryFactory.DeleteAllData();
                RepositoryFactory.Policy.Save(new Policy
                {
                    DefaultBorrowingLimit = 3, DefaultLoanDays = 7, PenaltyPerDay = 10m, GraceDays = 0
                });
                DatabaseSeeder.Seed();
            });
        }

        /// <param name="damagePhotoPath">Picture for the sample damaged return; may be null.</param>
        public static void Reseed(string damagePhotoPath)
        {
            RepositoryFactory.RunInTransaction(() =>
            {
                RemoveAll();
                Load(damagePhotoPath);
            });
        }

        private static DateTime Day(int offset)
        {
            return DateTime.Today.AddDays(offset);
        }

        // A working-hours time on a past or present day, never later than now.
        private static DateTime At(int offset)
        {
            DateTime value = Day(offset).AddHours(9);
            return value > DateTime.Now ? DateTime.Now : value;
        }

        private static void Load(string photo)
        {
            // ---------- accounts ----------
            int admin = RepositoryFactory.Users.FindByUsername("admin").UserId;
            int staff = RepositoryFactory.Users.FindByUsername("staff").UserId;
            AddStaff("assistant", "Cruz, Ana", "assist123", true);
            AddStaff("intern", "Lim, Paolo", "intern123", false);

            // ---------- categories and locations ----------
            int camera = Category("Camera", "Still and video cameras", true);
            int laptop = Category("Laptop", "Portable computers", true);
            int projector = Category("Projector", "Projectors and display equipment", true);
            int audio = Category("Audio", "Microphones, speakers and recorders", true);
            int accessory = Category("Accessories", "Tripods, cables and lights", true);
            Category("Film Equipment", "No longer stocked", false);

            int media = Place("Media Room", "Media production room", true);
            int itRoom = Place("IT Room", "IT office storage", true);
            int cabinet = Place("AV Cabinet", "Audio-visual cabinet", true);
            int store = Place("Main Storeroom", "Ground floor storeroom", true);
            Place("Old Annex", "Closed for renovation", false);

            // ---------- equipment: every status and condition ----------
            int canon = Item("CAM-001", "Canon EOS Camera", camera, media, "Canon", "EOS 90D", 62000m, EquipmentStatus.Available, EquipmentCondition.Excellent);
            int sony = Item("CAM-002", "Sony Video Camera", camera, media, "Sony", "FDR-AX43", 48000m, EquipmentStatus.CheckedOut, EquipmentCondition.Good);
            int nikon = Item("CAM-003", "Nikon DSLR", camera, store, "Nikon", "D3500", 28000m, EquipmentStatus.Lost, EquipmentCondition.Missing);
            int dell = Item("LAP-014", "Dell Latitude Laptop", laptop, itRoom, "Dell", "Latitude 5420", 55000m, EquipmentStatus.CheckedOut, EquipmentCondition.Good);
            int lenovo = Item("LAP-015", "Lenovo ThinkPad", laptop, itRoom, "Lenovo", "E14", 47000m, EquipmentStatus.Available, EquipmentCondition.Good);
            int acer = Item("LAP-002", "Acer Aspire Laptop", laptop, store, "Acer", "Aspire 5", 30000m, EquipmentStatus.Retired, EquipmentCondition.Fair);
            int epson = Item("PRO-008", "Epson Projector", projector, cabinet, "Epson", "EB-X06", 26000m, EquipmentStatus.UnderMaintenance, EquipmentCondition.Damaged);
            int benq = Item("PRO-009", "BenQ Projector", projector, cabinet, "BenQ", "MX550", 24000m, EquipmentStatus.Available, EquipmentCondition.Good);
            int acerProjector = Item("PRO-010", "Acer Projector", projector, cabinet, "Acer", "X1128H", 21000m, EquipmentStatus.UnderMaintenance, EquipmentCondition.Fair);
            int mic = Item("MIC-021", "Wireless Microphone", audio, media, "Shure", "BLX24", 18000m, EquipmentStatus.Available, EquipmentCondition.Good);
            int speaker = Item("SPK-003", "Portable PA Speaker", audio, store, "JBL", "EON ONE", 32000m, EquipmentStatus.Reserved, EquipmentCondition.Good);
            int recorder = Item("REC-004", "Audio Recorder", audio, media, "Zoom", "H4n Pro", 12000m, EquipmentStatus.UnderMaintenance, EquipmentCondition.Fair);
            int tripod = Item("TRI-001", "Camera Tripod", accessory, media, "Manfrotto", "Compact", 3500m, EquipmentStatus.Available, EquipmentCondition.Good, 5);
            int light = Item("LGT-001", "LED Light Panel", accessory, media, "Godox", "SL60W", 7500m, EquipmentStatus.Available, EquipmentCondition.Fair, 3);
            // More stock for testing: several units, partial loans and partial maintenance.
            int gopro = Item("CAM-004", "GoPro Action Camera", camera, media, "GoPro", "HERO11", 24000m, EquipmentStatus.Available, EquipmentCondition.Good, 4);
            int hp = Item("LAP-016", "HP ProBook Laptop", laptop, itRoom, "HP", "ProBook 450 G9", 52000m, EquipmentStatus.Available, EquipmentCondition.Excellent, 8);
            int optoma = Item("PRO-011", "Optoma Projector", projector, cabinet, "Optoma", "HD146X", 29000m, EquipmentStatus.Available, EquipmentCondition.Excellent);
            int bluetooth = Item("SPK-004", "Bluetooth Speaker", audio, cabinet, "Anker", "Soundcore 3", 4500m, EquipmentStatus.Available, EquipmentCondition.Good, 2);
            int hdmi = Item("ACC-002", "HDMI Cable 10m", accessory, store, "Ugreen", "HD118", 650m, EquipmentStatus.Available, EquipmentCondition.Good, 10);
            int lumix = Item("CAM-005", "Panasonic Lumix Camera", camera, media, "Panasonic", "DC-G100", 38000m, EquipmentStatus.Available, EquipmentCondition.Good, 2);
            int osmo = Item("CAM-006", "DJI Osmo Pocket", camera, media, "DJI", "Osmo Pocket 3", 32000m, EquipmentStatus.Available, EquipmentCondition.Excellent, 3);
            int macbook = Item("LAP-017", "MacBook Air", laptop, itRoom, "Apple", "M2 13-inch", 68000m, EquipmentStatus.Available, EquipmentCondition.Excellent, 5);
            int vivobook = Item("LAP-018", "Asus VivoBook Laptop", laptop, store, "Asus", "VivoBook 15", 36000m, EquipmentStatus.Available, EquipmentCondition.Good, 5);
            int viewsonic = Item("PRO-012", "ViewSonic Projector", projector, cabinet, "ViewSonic", "PA503S", 22000m, EquipmentStatus.UnderMaintenance, EquipmentCondition.Fair);
            int sonyProj = Item("PRO-013", "Sony Projector", projector, store, "Sony", "VPL-DX221", 34000m, EquipmentStatus.Lost, EquipmentCondition.Missing);
            int lavalier = Item("MIC-022", "Lavalier Microphone Set", audio, media, "Rode", "Wireless GO II", 9500m, EquipmentStatus.Available, EquipmentCondition.Good, 6);
            int speakerphone = Item("SPK-005", "Conference Speakerphone", audio, itRoom, "Jabra", "Speak 510", 8000m, EquipmentStatus.Available, EquipmentCondition.Good, 3);
            int cord = Item("ACC-003", "Extension Cord 5m", accessory, store, "Omni", "WER-305", 450m, EquipmentStatus.Available, EquipmentCondition.Good, 12);
            int screen = Item("ACC-004", "Portable Projector Screen", accessory, cabinet, "Elite Screens", "Tripod 84in", 6000m, EquipmentStatus.Available, EquipmentCondition.Good, 2);

            // ---------- borrowers: active, suspended and inactive ----------
            int jamie = Person("BRW-1001", "Rivera, Jamie", "Department of Computing Education (DCE)", "0917-555-0101", 3);
            int morgan = Person("BRW-1002", "Santos, Morgan", "Department of Arts and Sciences Education (DASE)", "0917-555-0102", 2);
            int lee = Person("BRW-1003", "Garcia, Lee", "Department of Computing Education (DCE)", "0917-555-0103", 2, true, "Unresolved damage report", admin);
            int alex = Person("BRW-1004", "Reyes, Alex", "Department of Computing Education (DCE)", "0917-555-0104", 3);
            int sam = Person("BRW-1005", "Dela Cruz, Sam", "Department of Teacher Education (DTE)", "0917-555-0105", 5);
            int kim = Person("BRW-1006", "Tan, Kim", "Department of Business Administration Education (DBAE)", "0917-555-0106", 3);
            int robin = Person("BRW-1007", "Flores, Robin", "Graduate School (GS)", "0917-555-0107", 2, false);
            // Eligible with no loans, at the limit with one loan, suspended, and one with a loan and a pickup.
            int carla = Person("BRW-1008", "Mendoza, Carla", "Department of Teacher Education (DTE)", "0917-555-0108", 3);
            int noel = Person("BRW-1009", "Villanueva, Noel", "Department of Business Administration Education (DBAE)", "0917-555-0109", 1);
            int dina = Person("BRW-1010", "Ocampo, Dina", "Department of Accounting Education (DAE)", "0917-555-0110", 2, true, "Repeated late returns", admin);
            int rex = Person("BRW-1011", "Bautista, Rex", "Graduate School (GS)", "0917-555-0111", 2);
            // Ten more: mostly eligible, two suspended, one inactive, one with a limit above the policy maximum.
            int bea = Person("BRW-1012", "Aquino, Bea", "Department of Criminal Justice Education (DCJE)", "0917-555-0112", 3);
            int marco = Person("BRW-1013", "Castillo, Marco", "Department of Engineering Education (DEE)", "0917-555-0113", 3);
            int liza = Person("BRW-1014", "Domingo, Liza", "Department of Hospitality Education (DHE)", "0917-555-0114", 2);
            int paul = Person("BRW-1015", "Espino, Paul", "Department of Accounting Education (DAE)", "0917-555-0115", 3);
            int joy = Person("BRW-1016", "Fernandez, Joy", "Department of Computing Education (DCE)", "0917-555-0116", 3);
            int ken = Person("BRW-1017", "Gonzales, Ken", "Department of Arts and Sciences Education (DASE)", "0917-555-0117", 2, true, "Unpaid damage charge", admin);
            int tina = Person("BRW-1018", "Herrera, Tina", "Graduate School (GS)", "0917-555-0118", 1);
            int vince = Person("BRW-1019", "Ignacio, Vince", "Department of Teacher Education (DTE)", "0917-555-0119", 3, false);
            int nina = Person("BRW-1020", "Javier, Nina", "Department of Business Administration Education (DBAE)", "0917-555-0120", 3, true, "Overdue items not returned", admin);
            int ian = Person("BRW-1021", "Lopez, Ian", "Department of Hospitality Education (DHE)", "0917-555-0121", 5);

            // ---------- reservations: every status ----------
            Reserve(benq, jamie, 0, 2, ReservationStatus.Confirmed, "Ready for pickup today");
            Reserve(speaker, kim, 3, 4, ReservationStatus.Confirmed, "Foundation day program");
            Reserve(canon, alex, 5, 6, ReservationStatus.Confirmed, "Documentary project");
            Reserve(speaker, sam, 3, 4, ReservationStatus.Waitlisted, "Department seminar");
            Reserve(mic, morgan, 2, 2, ReservationStatus.Declined, "Request arrived too late");
            Reserve(lenovo, jamie, 7, 8, ReservationStatus.Cancelled, "Class moved online");
            int fulfilled = Reserve(mic, sam, -6, -4, ReservationStatus.Fulfilled, "Faculty meeting");
            // A second pickup today, a multi-unit booking, and a request still waiting for approval.
            Reserve(optoma, carla, 0, 1, ReservationStatus.Confirmed, "Ready for pickup today: class presentation");
            Reserve(hp, rex, 0, 3, ReservationStatus.Confirmed, "Laptop lab session", 3);
            Reserve(gopro, alex, 4, 5, ReservationStatus.Pending, "Awaiting approval");
            Reserve(bluetooth, dina, 6, 7, ReservationStatus.Declined, "Borrower is suspended");
            // Ten more, in every status.
            Reserve(macbook, bea, 1, 3, ReservationStatus.Confirmed, "Design class", 2);
            Reserve(vivobook, marco, 0, 2, ReservationStatus.Confirmed, "Ready for pickup today: programming workshop", 2);
            Reserve(vivobook, paul, 5, 7, ReservationStatus.Confirmed, "Accounting lab session", 3);
            Reserve(lavalier, liza, 3, 4, ReservationStatus.Confirmed, "Recital", 2);
            Reserve(speakerphone, joy, 1, 1, ReservationStatus.Pending, "Online meeting with the partner school");
            Reserve(lumix, paul, 6, 8, ReservationStatus.Confirmed, "Photography practicum", 2);
            Reserve(lumix, joy, 6, 8, ReservationStatus.Waitlisted, "Photography class");
            Reserve(cord, ian, 1, 2, ReservationStatus.Cancelled, "Event moved", 2);
            Reserve(viewsonic, joy, 3, 4, ReservationStatus.Declined, "Projector is under repair");
            int lavFulfilled = Reserve(lavalier, bea, -20, -18, ReservationStatus.Fulfilled, "Recital rehearsal", 2);

            // ---------- active loans ----------
            // Due in the future.
            Loan(sam, staff, -2, 5, null, 0m, null, EquipmentCondition.Good,
                Line(sony, 1, "Battery; Charger; Memory card"), Line(tripod, 2, ""));
            // Overdue, with a reminder already recorded.
            int overdue = Loan(morgan, admin, -10, -3, null, 0m, null, EquipmentCondition.Good,
                Line(dell, 1, "Charger; Laptop bag"));
            RepositoryFactory.Reminders.Add(new ReminderRecord
            {
                CheckoutId = overdue, SentAt = At(-2), Note = "Called the borrower; promised to return this week.", UserId = staff
            });
            // Overdue, no reminder yet.
            Loan(kim, staff, -8, -1, null, 0m, null, EquipmentCondition.Fair, Line(light, 1, ""));
            // Several units on loan (units 2 and 3), so the other laptops stay free.
            Loan(rex, staff, -3, 4, null, 0m, null, EquipmentCondition.Excellent, Line(hp, 2, "Charger; Laptop bag", 2));
            // Borrower at the borrowing limit (limit 1, one active checkout).
            Loan(noel, staff, -1, 6, null, 0m, null, EquipmentCondition.Good, Line(hdmi, 2, "", 1));
            // Overdue with several units and two reminders.
            int cables = Loan(jamie, admin, -12, -4, null, 0m, null, EquipmentCondition.Good, Line(hdmi, 3, "", 3));
            RepositoryFactory.Reminders.Add(new ReminderRecord
            {
                CheckoutId = cables, SentAt = At(-3), Note = "Sent a reminder by message.", UserId = staff
            });
            RepositoryFactory.Reminders.Add(new ReminderRecord
            {
                CheckoutId = cables, SentAt = At(-1), Note = "Called; no answer.", UserId = admin
            });
            // Two items on one checkout with a partial return: one GoPro is back, two GoPros and the speaker are still out.
            int split = Loan(alex, staff, -4, 2, null, 0m, null, EquipmentCondition.Good,
                Line(gopro, 3, "Battery; Mount; Memory card", 1), Line(bluetooth, 1, "Charger; Audio cable", 1));
            ReturnUnit(split, -1, gopro, 1, EquipmentCondition.Good, "One camera returned early.");

            // Ten more active loans. Each loan has its own unit numbers.
            Loan(bea, staff, -2, 5, null, 0m, null, EquipmentCondition.Excellent, Line(macbook, 1, "Charger", 1));
            Loan(marco, admin, -1, 2, null, 0m, null, EquipmentCondition.Excellent, Line(osmo, 1, "Battery; Charger; Gimbal case", 1));
            // Two items on one checkout.
            Loan(liza, staff, -5, 2, null, 0m, null, EquipmentCondition.Good,
                Line(vivobook, 2, "Charger; Mouse", 1), Line(cord, 1, "", 8));
            // Several units, with one microphone already back (the second of the three).
            int lavs = Loan(paul, staff, -3, 4, null, 0m, null, EquipmentCondition.Good, Line(lavalier, 3, "Clips; Batteries", 1));
            ReturnUnit(lavs, -1, lavalier, 2, EquipmentCondition.Good, "One microphone returned early.");
            // Overdue, no reminder yet.
            Loan(joy, staff, -9, -2, null, 0m, null, EquipmentCondition.Good, Line(speakerphone, 1, "USB cable", 1));
            // Borrower at the borrowing limit (limit 1).
            Loan(tina, admin, -1, 3, null, 0m, null, EquipmentCondition.Good, Line(cord, 3, "", 1));
            // Due tomorrow.
            Loan(ian, staff, -2, 1, null, 0m, null, EquipmentCondition.Good, Line(screen, 1, "Carrying bag; Tripod stand", 1));
            // Overdue by one day, with a reminder.
            int lateLumix = Loan(bea, staff, -4, -1, null, 0m, null, EquipmentCondition.Good, Line(lumix, 1, "Battery; Charger; Strap", 1));
            RepositoryFactory.Reminders.Add(new ReminderRecord
            {
                CheckoutId = lateLumix, SentAt = At(0), Note = "Called the borrower; will return today.", UserId = staff
            });
            Loan(paul, staff, -6, 1, null, 0m, null, EquipmentCondition.Good, Line(cord, 4, "", 4));
            // Overdue with two reminders.
            int lateMac = Loan(marco, admin, -7, -2, null, 0m, null, EquipmentCondition.Excellent, Line(macbook, 1, "Charger", 2));
            RepositoryFactory.Reminders.Add(new ReminderRecord
            {
                CheckoutId = lateMac, SentAt = At(-1), Note = "Sent a reminder by message.", UserId = staff
            });
            RepositoryFactory.Reminders.Add(new ReminderRecord
            {
                CheckoutId = lateMac, SentAt = At(0), Note = "Called; asked to return it today.", UserId = admin
            });

            // ---------- returned loans ----------
            // On time, picked up from a reservation.
            int meeting = Loan(sam, staff, -6, -4, -4, 0m, fulfilled, EquipmentCondition.Good, Line(mic, 1, "Receiver; Batteries"));
            Return(meeting, -4, mic, EquipmentCondition.Good, "No issue", null, "Returned complete.");
            Reservation linked = RepositoryFactory.Reservations.GetById(fulfilled);
            linked.CheckoutId = meeting;
            RepositoryFactory.Reservations.Update(linked);

            // Three days late: penalty of 3 x 10.
            int late = Loan(alex, staff, -20, -13, -10, 30m, null, EquipmentCondition.Excellent, Line(canon, 1, "Battery; Charger; Lens cap"));
            Return(late, -10, canon, EquipmentCondition.Excellent, "No issue", null, "Returned three days late.");

            // Damaged: open report and a new work order.
            int broken = Loan(lee, staff, -9, -5, -5, 0m, null, EquipmentCondition.Good, Line(epson, 1, "Power cord; HDMI cable; Remote"));
            Return(broken, -5, epson, EquipmentCondition.Damaged, "Damage", null, "Lens cracked.", photo, true);
            Damage(epson, broken, -5, "Returned damaged; was Good at checkout. Lens cracked.", ReturnManager.Open, null, null, null);

            // Missing accessory: under review.
            int cable = Loan(jamie, admin, -15, -12, -12, 0m, null, EquipmentCondition.Good, Line(lenovo, 1, "Charger; Power cord; Laptop bag"));
            Return(cable, -12, lenovo, EquipmentCondition.Good, "Missing accessory", "Lenovo ThinkPad: Laptop bag", "Bag not returned.");
            Damage(lenovo, cable, -12, "Missing accessories: Laptop bag.", ReturnManager.UnderReview, null, null, admin);

            // Damaged and already resolved with a charge.
            int stand = Loan(morgan, staff, -30, -25, -25, 0m, null, EquipmentCondition.Good, Line(tripod, 1, ""));
            Return(stand, -25, tripod, EquipmentCondition.Fair, "Damage", null, "Leg lock loose.");
            Damage(tripod, stand, -25, "Leg lock loose.", ReturnManager.Resolved, 250m, "Repaired; borrower paid the charge.", admin);

            // Item never came back.
            int gone = Loan(lee, admin, -45, -40, -35, 50m, null, EquipmentCondition.Good, Line(nikon, 1, "Battery; Camera bag"));
            Return(gone, -35, nikon, EquipmentCondition.Missing, "Loss", "Nikon DSLR", "Reported lost by the borrower.", null, false, true);
            Damage(nikon, gone, -35, "Item not returned (1 unit(s)).", ReturnManager.Open, null, null, null);

            // More returned loans, spread over several months for the report filters.
            int onTime = Loan(kim, staff, -14, -8, -8, 0m, null, EquipmentCondition.Excellent, Line(hp, 2, "Charger; Laptop bag"));
            Return(onTime, -8, hp, EquipmentCondition.Excellent, "No issue", null, "Returned complete.");

            int lateSpeaker = Loan(sam, staff, -18, -12, -8, 40m, null, EquipmentCondition.Good, Line(bluetooth, 1, "Charger; Audio cable"));
            Return(lateSpeaker, -8, bluetooth, EquipmentCondition.Good, "No issue", null, "Returned four days late.");

            int early = Loan(morgan, staff, -75, -68, -69, 0m, null, EquipmentCondition.Excellent, Line(canon, 1, "Battery; Charger; Lens cap"));
            Return(early, -69, canon, EquipmentCondition.Excellent, "No issue", null, "Returned a day early.");

            int old = Loan(sam, admin, -100, -93, -93, 0m, null, EquipmentCondition.Good, Line(dell, 1, "Charger; Laptop bag"));
            Return(old, -93, dell, EquipmentCondition.Good, "No issue", null, "Returned complete.");

            int lateMic = Loan(kim, staff, -55, -50, -49, 10m, null, EquipmentCondition.Good, Line(mic, 1, "Receiver; Batteries"));
            Return(lateMic, -49, mic, EquipmentCondition.Good, "No issue", null, "Returned one day late.");

            // Late and damaged, resolved with a charge. The borrower is now inactive.
            int housing = Loan(robin, staff, -50, -45, -44, 10m, null, EquipmentCondition.Good, Line(gopro, 1, "Battery; Mount"));
            Return(housing, -44, gopro, EquipmentCondition.Fair, "Damage", null, "Housing scratched.");
            Damage(gopro, housing, -44, "Housing scratched.", ReturnManager.Resolved, 150m, "Borrower paid for a replacement housing.", admin);

            // Ten more returned loans: on time, late, damaged, missing accessory, lost and from a reservation.
            int lab = Loan(joy, staff, -25, -18, -18, 0m, null, EquipmentCondition.Good, Line(vivobook, 1, "Charger; Laptop bag"));
            Return(lab, -18, vivobook, EquipmentCondition.Good, "No issue", null, "Returned complete.");

            int video = Loan(paul, staff, -33, -28, -26, 20m, null, EquipmentCondition.Excellent, Line(osmo, 1, "Battery; Charger; Gimbal case"));
            Return(video, -26, osmo, EquipmentCondition.Excellent, "No issue", null, "Returned two days late.");

            int rehearsal = Loan(bea, staff, -20, -18, -18, 0m, lavFulfilled, EquipmentCondition.Good, Line(lavalier, 2, "Clips; Batteries"));
            Return(rehearsal, -18, lavalier, EquipmentCondition.Good, "No issue", null, "Returned complete.");
            Reservation linkedLav = RepositoryFactory.Reservations.GetById(lavFulfilled);
            linkedLav.CheckoutId = rehearsal;
            RepositoryFactory.Reservations.Update(linkedLav);

            int scratch = Loan(marco, staff, -12, -6, -6, 0m, null, EquipmentCondition.Good, Line(lumix, 1, "Battery; Charger; Strap"));
            Return(scratch, -6, lumix, EquipmentCondition.Damaged, "Damage", null, "Lens scratched.", photo, true);
            Damage(lumix, scratch, -6, "Returned damaged; was Good at checkout. Lens scratched.", ReturnManager.Open, null, null, null);

            int adapter = Loan(liza, admin, -15, -10, -10, 0m, null, EquipmentCondition.Good, Line(speakerphone, 1, "Power adapter; USB cable"));
            Return(adapter, -10, speakerphone, EquipmentCondition.Good, "Missing accessory", "Conference Speakerphone: USB cable", "USB cable not returned.");
            Damage(speakerphone, adapter, -10, "Missing accessories: USB cable.", ReturnManager.UnderReview, null, null, admin);

            int projLost = Loan(tina, admin, -70, -65, -60, 50m, null, EquipmentCondition.Good, Line(sonyProj, 1, "Power cord; Remote; VGA cable"));
            Return(projLost, -60, sonyProj, EquipmentCondition.Missing, "Loss", "Sony Projector", "Reported lost by the borrower.", null, false, true);
            Damage(sonyProj, projLost, -60, "Item not returned (1 unit(s)).", ReturnManager.Open, null, null, null);

            int cone = Loan(ken, staff, -40, -35, -34, 10m, null, EquipmentCondition.Good, Line(bluetooth, 1, "Charger; Audio cable"));
            Return(cone, -34, bluetooth, EquipmentCondition.Damaged, "Damage", null, "Speaker cone torn.");
            Damage(bluetooth, cone, -34, "Speaker cone torn.", ReturnManager.UnderReview, 400m, "Charge assessed; awaiting payment.", admin);

            int eightDays = Loan(nina, staff, -50, -43, -35, 80m, null, EquipmentCondition.Good, Line(macbook, 1, "Charger"));
            Return(eightDays, -35, macbook, EquipmentCondition.Good, "No issue", null, "Returned eight days late.");

            int cords = Loan(ian, staff, -9, -6, -6, 0m, null, EquipmentCondition.Good, Line(cord, 2, ""));
            Return(cords, -6, cord, EquipmentCondition.Good, "No issue", null, "Returned complete.");

            int term = Loan(vince, staff, -95, -88, -88, 0m, null, EquipmentCondition.Good, Line(benq, 1, "Power cord; Remote"));
            Return(term, -88, benq, EquipmentCondition.Good, "No issue", null, "Returned complete.");

            // ---------- maintenance: every status ----------
            Work(epson, "Lens cracked.", MaintenanceStatus.Reported, -5, null, null, null, 0m, null, EquipmentStatus.Available);
            Work(recorder, "Input jack is noisy.", MaintenanceStatus.Scheduled, -2, 3, "R. Mendoza", "AudioFix Davao", 800m, null, EquipmentStatus.Available);
            Work(acerProjector, "Lamp flickers.", MaintenanceStatus.InProgress, -6, -1, "J. Uy", "TechCare Services", 1500m, null, EquipmentStatus.Available);
            Work(canon, "Sensor cleaning.", MaintenanceStatus.Completed, -60, -58, "R. Mendoza", "CamCenter", 1200m, "Cleaned sensor and updated firmware.", EquipmentStatus.Available);
            Work(dell, "Battery drains quickly.", MaintenanceStatus.Completed, -40, -37, "J. Uy", "TechCare Services", 3200m, "Replaced battery.", EquipmentStatus.Available);
            Work(benq, "Remote not responding.", MaintenanceStatus.Cancelled, -20, -18, null, null, 0m, null, EquipmentStatus.Available);
            // Only some units are affected, so the rest stay available.
            Work(hp, "Keyboard keys not responding.", MaintenanceStatus.InProgress, -3, -2, "J. Uy", "TechCare Services", 900m, null, EquipmentStatus.Available, 1);
            // Blocks one panel only from its scheduled date, so a loan due after that date is affected.
            Work(light, "Replace worn dimmer knob.", MaintenanceStatus.Scheduled, -1, 10, "R. Mendoza", "LightWorks Davao", 600m, null, EquipmentStatus.Available, 1);
            Work(lenovo, "Keyboard replacement.", MaintenanceStatus.Completed, -90, -87, "J. Uy", "TechCare Services", 2500m, "Replaced the keyboard.", EquipmentStatus.Available);
            Work(mic, "Receiver static noise.", MaintenanceStatus.Completed, -120, -116, "R. Mendoza", "AudioFix Davao", 1800m, "Replaced the antenna.", EquipmentStatus.Available);
            // Ten more work orders, in every status. Whole-asset orders and orders for only some units.
            Work(viewsonic, "No image output.", MaintenanceStatus.InProgress, -4, -3, "J. Uy", "TechCare Services", 1800m, null, EquipmentStatus.Available);
            Work(macbook, "Battery service program.", MaintenanceStatus.Scheduled, -1, 6, "R. Mendoza", "iCare Davao", 1500m, null, EquipmentStatus.Available, 1);
            Work(vivobook, "Screen flickering.", MaintenanceStatus.Reported, -1, null, null, null, 0m, null, EquipmentStatus.Available, 1);
            Work(lavalier, "Intermittent dropouts on two receivers.", MaintenanceStatus.InProgress, -5, -4, "R. Mendoza", "AudioFix Davao", 700m, null, EquipmentStatus.Available, 2);
            Work(lumix, "Autofocus not locking.", MaintenanceStatus.Scheduled, -2, 9, "J. Uy", "CamCenter", 1100m, null, EquipmentStatus.Available, 1);
            Work(cord, "Frayed insulation.", MaintenanceStatus.Completed, -45, -43, "R. Mendoza", "ElectroMart Repair", 300m, "Replaced two damaged cords.", EquipmentStatus.Available, 2);
            Work(speakerphone, "No microphone pickup.", MaintenanceStatus.Completed, -70, -66, "J. Uy", "TechCare Services", 1400m, "Replaced the microphone board.", EquipmentStatus.Available);
            Work(screen, "Tripod leg will not lock.", MaintenanceStatus.Cancelled, -25, -23, null, null, 0m, null, EquipmentStatus.Available);
            Work(osmo, "Gimbal motor noise.", MaintenanceStatus.Completed, -30, -27, "R. Mendoza", "CamCenter", 2200m, "Replaced the gimbal motor.", EquipmentStatus.Available);
            Work(hdmi, "Connector bent.", MaintenanceStatus.Reported, -2, null, null, null, 0m, null, EquipmentStatus.Available, 1);

            // ---------- equipment history ----------
            foreach (Equipment item in RepositoryFactory.Equipment.GetAll())
                History(item.EquipmentId, "Acquisition", "", item.Quantity + " unit(s) at " + item.StorageLocation, "Initial purchase", admin, -200);
            History(speaker, "Location", "Media Room", "Main Storeroom", "Moved to larger storage", admin, -90);
            History(tripod, "Quantity", "4", "5", "Stock adjustment after count", admin, -75);
            History(light, "Write-off", "4", "3", "Broken panel discarded", admin, -50);
            History(acer, "Status", "Available", "Retired", "Too old for class use", admin, -30);
            History(nikon, "Status", "CheckedOut", "Lost", "Return of checkout #" + gone, admin, -35);
            History(epson, "Condition", "Good", "Damaged", "Return of checkout #" + broken, staff, -5);
            History(sony, "Status", "Available", "CheckedOut", "Loan to faculty", staff, -2);
            History(gopro, "Quantity", "3", "4", "Added one unit after the equipment count", admin, -120);
            History(hdmi, "Write-off", "12", "10", "Damaged cables discarded", admin, -60);
            History(hp, "Location", "Main Storeroom", "IT Room", "Moved closer to the computer lab", admin, -40);
            History(lavalier, "Quantity", "4", "6", "Two more sets bought for the recital season", admin, -110);
            History(macbook, "Location", "Main Storeroom", "IT Room", "Moved to the IT room for easier issuing", admin, -45);
            History(cord, "Write-off", "14", "12", "Two frayed cords discarded", admin, -43);
            History(sonyProj, "Status", "CheckedOut", "Lost", "Return of checkout #" + projLost, admin, -60);
            History(viewsonic, "Condition", "Good", "Fair", "Dim image noticed during class", staff, -4);
        }

        private static void AddStaff(string username, string fullName, string password, bool active)
        {
            string salt;
            var user = new Staff { Username = username, FullName = fullName, IsActive = active };
            user.PasswordHash = PasswordHasher.Hash(password, out salt);
            user.PasswordSalt = salt;
            RepositoryFactory.Users.Add(user);
        }

        private static int Category(string name, string description, bool active)
        {
            var item = new EquipmentCategory { Name = name, Description = description, IsActive = active };
            RepositoryFactory.EquipmentCategories.Add(item);
            return item.EquipmentCategoryId;
        }

        private static int Place(string name, string description, bool active)
        {
            var item = new Location { Name = name, Description = description, IsActive = active };
            RepositoryFactory.Locations.Add(item);
            return item.LocationId;
        }

        private static int Item(string tag, string name, int categoryId, int locationId, string brand, string model, decimal cost,
            EquipmentStatus status, EquipmentCondition condition, int quantity = 1)
        {
            var item = new Equipment
            {
                AssetTag = tag, Name = name, Description = brand + " " + model + " for school use",
                CategoryId = categoryId, Category = RepositoryFactory.EquipmentCategories.GetById(categoryId).Name,
                LocationId = locationId, StorageLocation = RepositoryFactory.Locations.GetById(locationId).Name,
                Brand = brand, Model = model, SerialNumber = "SN-" + tag, Cost = cost, PurchaseDate = Day(-200),
                WarrantyExpiry = Day(165), Status = status, Condition = condition, Quantity = quantity
            };
            RepositoryFactory.Equipment.Add(item);
            UnitStock.Initialize(item);
            return item.EquipmentId;
        }

        private static int Person(string code, string name, string group, string contact, int limit,
            bool active = true, string suspension = null, int? suspendedBy = null)
        {
            var item = new Borrower
            {
                BorrowerCode = code, FullName = name, DepartmentOrClass = group, ContactNumber = contact,
                BorrowingLimit = limit, IsActive = active, IsEligible = suspension == null,
                SuspensionReason = suspension, SuspendedByUserId = suspendedBy,
                SuspendedAt = suspension == null ? (DateTime?)null : At(-5)
            };
            RepositoryFactory.Borrowers.Add(item);
            return item.BorrowerId;
        }

        private static int Reserve(int equipmentId, int borrowerId, int from, int to, ReservationStatus status, string notes, int quantity = 1)
        {
            var item = new Reservation
            {
                EquipmentId = equipmentId, BorrowerId = borrowerId, PickupDate = Day(from), ReturnDate = Day(to),
                Status = status, Notes = notes, Quantity = quantity, CreatedAt = At(Math.Min(from, 0) - 2)
            };
            RepositoryFactory.Reservations.Add(item);
            return item.ReservationId;
        }

        private static KeyValuePair<CheckoutItem, string> Line(int equipmentId, int quantity, string accessories)
        {
            return new KeyValuePair<CheckoutItem, string>(
                new CheckoutItem { EquipmentId = equipmentId, Quantity = quantity }, accessories);
        }

        // For a loan of specific units, so two loans of the same item do not share unit numbers.
        private static KeyValuePair<CheckoutItem, string> Line(int equipmentId, int quantity, string accessories, int firstUnit)
        {
            return new KeyValuePair<CheckoutItem, string>(
                new CheckoutItem { EquipmentId = equipmentId, Quantity = quantity,
                    UnitNumbers = Enumerable.Range(firstUnit, quantity).ToArray() }, accessories);
        }

        private static int Loan(int borrowerId, int userId, int from, int due, int? returned, decimal penalty,
            int? reservationId, EquipmentCondition condition, params KeyValuePair<CheckoutItem, string>[] lines)
        {
            var checkout = new Checkout
            {
                BorrowerId = borrowerId, IssuedByUserId = userId, CheckoutDate = Day(from), DueDate = Day(due),
                ActualReturnDate = returned.HasValue ? Day(returned.Value) : (DateTime?)null,
                PenaltyAmount = penalty, ReservationId = reservationId, ConditionAtCheckout = condition
            };
            foreach (var line in lines)
            {
                if (line.Key.UnitNumbers.Length == 0)
                    line.Key.UnitNumbers = Enumerable.Range(1, line.Key.Quantity).ToArray();
                line.Key.ConditionAtCheckout = condition;
                checkout.Items.Add(line.Key);
            }
            RepositoryFactory.Checkouts.Add(checkout);

            // The return screen reads the issued accessories from this note.
            foreach (var line in lines)
                Report(line.Key.EquipmentId, checkout.CheckoutId, condition, "Accessories issued: " + line.Value, from);
            return checkout.CheckoutId;
        }

        private static void Report(int equipmentId, int checkoutId, EquipmentCondition condition, string notes, int offset)
        {
            RepositoryFactory.ConditionReports.Add(new ConditionReport
            {
                EquipmentId = equipmentId, CheckoutId = checkoutId, Condition = condition, Notes = notes, ReportedAt = At(offset)
            });
        }

        private static void Return(int checkoutId, int offset, int equipmentId, EquipmentCondition condition, string issue,
            string missing, string notes, string photo = null, bool maintenance = false, bool lost = false)
        {
            var record = new ReturnRecord
            {
                CheckoutId = checkoutId, ReturnedAt = Day(offset), ReturnedCondition = condition, IssueType = issue,
                MissingAccessories = missing ?? string.Empty, Notes = notes, PhotoPath = photo, RequiresMaintenance = maintenance
            };
            record.Items.Add(new ReturnItemAssessment { EquipmentId = equipmentId, ConditionAtReturn = condition, Missing = lost });
            RepositoryFactory.Returns.Add(record);
            Report(equipmentId, checkoutId, condition, "Returned. " + notes, offset);
        }

        // Returns one unit (by its position on the loan) and leaves the checkout open for the remaining units.
        private static void ReturnUnit(int checkoutId, int offset, int equipmentId, int position,
            EquipmentCondition condition, string notes)
        {
            var record = new ReturnRecord
            {
                CheckoutId = checkoutId, ReturnedAt = Day(offset), ReturnedCondition = condition, IssueType = "No issue",
                MissingAccessories = string.Empty, Notes = notes, RequiresMaintenance = false
            };
            record.Items.Add(new ReturnItemAssessment { EquipmentId = equipmentId, UnitNumber = position, ConditionAtReturn = condition });
            RepositoryFactory.Returns.Add(record);
            Report(equipmentId, checkoutId, condition, "Returned. " + notes, offset);
        }

        private static void Damage(int equipmentId, int checkoutId, int offset, string description, string status,
            decimal? charge, string resolution, int? reviewer)
        {
            RepositoryFactory.DamageReports.Add(new DamageReport
            {
                EquipmentId = equipmentId, CheckoutId = checkoutId, Description = description, ReportedAt = At(offset),
                Status = status, Resolved = status == ReturnManager.Resolved, Charge = charge,
                ResolutionNotes = resolution, ReviewedByUserId = reviewer
            });
        }

        private static void Work(int equipmentId, string issue, MaintenanceStatus status, int reported, int? scheduled,
            string technician, string vendor, decimal cost, string performed, EquipmentStatus before,
            int units = 0)
        {
            bool completed = status == MaintenanceStatus.Completed;
            var request = new MaintenanceRequest
            {
                EquipmentId = equipmentId, IssueDescription = issue, Status = status, ReportedAt = At(reported),
                ScheduledDate = scheduled.HasValue ? Day(scheduled.Value) : (DateTime?)null,
                CompletedDate = completed ? Day(scheduled.Value) : (DateTime?)null,
                AssignedTechnician = technician, Vendor = vendor, Cost = cost, WorkPerformed = performed,
                EquipmentStatusBeforeMaintenance = before
            };
            // Zero means the whole asset; otherwise the highest-numbered units are taken out of service.
            var active = UnitStock.Active(equipmentId).Select(u => u.Number);
            request.UnitNumbers = (units > 0 ? active.OrderByDescending(n => n).Take(units).OrderBy(n => n) : active).ToArray();
            request.AffectedUnits = request.UnitNumbers.Length;
            request.BlocksFromSchedule = status == MaintenanceStatus.Scheduled;
            RepositoryFactory.Maintenance.Add(request);
            History(equipmentId, "Work order", "", status.ToString(), issue, null, reported);

            if (completed)
                RepositoryFactory.MaintenanceRecords.Add(new MaintenanceRecord
                {
                    MaintenanceRequestId = request.MaintenanceRequestId, EquipmentId = equipmentId,
                    CompletedDate = Day(scheduled.Value), Technician = technician, Vendor = vendor, Cost = cost,
                    WorkPerformed = performed
                });
        }

        private static void History(int equipmentId, string type, string oldValue, string newValue, string reason,
            int? userId, int offset)
        {
            RepositoryFactory.EquipmentHistory.Add(new EquipmentHistory
            {
                EquipmentId = equipmentId, ChangeType = type, OldValue = oldValue, NewValue = newValue, Reason = reason,
                UserId = userId ?? RepositoryFactory.Users.FindByUsername("staff").UserId, ChangedAt = At(offset)
            });
        }
    }
}
