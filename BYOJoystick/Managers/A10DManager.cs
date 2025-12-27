using BYOJoystick.Controls;
using BYOJoystick.Managers.Base;
using VTOLVR.Multiplayer;
using MFDButtons = MFD.MFDButtons;

namespace BYOJoystick.Managers
{
    public class A10DManager : Manager
    {
        public override string GameName    => "A-10D";
        public override string ShortName   => "A10D";
        public override bool   IsMulticrew => false;

        private static string Dash           => "Local/DashCanvas";
        private static string JettisonAll    => "Local/DashCanvas/Dash/JettisonAll";
        private static string SideJoystick   => "Local/SideStickObjects";
        private static string CenterJoystick => "Local/CenterStickObjects";

        private CJoystick Joysticks(string name, string root, bool nullable, bool checkName, int idx)
        {
            return GetJoysticksByPaths(name, SideJoystick, CenterJoystick);
        }

        protected override void PreMapping()
        {
        }

        protected override void CreateFlightControls()
        {
            FlightAxisC("Joystick Pitch", "Joystick", Joysticks, CJoystick.SetPitch);
            FlightAxisC("Joystick Yaw", "Joystick", Joysticks, CJoystick.SetYaw);
            FlightAxisC("Joystick Roll", "Joystick", Joysticks, CJoystick.SetRoll);

            FlightAxis("Throttle", "Throttle", ByManifest<VRThrottle, CThrottle>, CThrottle.Set);
            FlightButton("Throttle Increase", "Throttle", ByManifest<VRThrottle, CThrottle>, CThrottle.Increase);
            FlightButton("Throttle Decrease", "Throttle", ByManifest<VRThrottle, CThrottle>, CThrottle.Decrease);

            FlightAxis("Brakes/Airbrakes Axis", "Throttle", ByManifest<VRThrottle, CThrottle>, CThrottle.TriggerAxis);
            FlightButton("Brakes/Airbrakes", "Throttle", ByManifest<VRThrottle, CThrottle>, CThrottle.Trigger);

            FlightButton("Flaps Cycle", "Flaps", ByManifest<VRLever, CLever>, CLever.Cycle, i: 9);
            FlightButton("Flaps Increase", "Flaps", ByManifest<VRLever, CLever>, CLever.Next, i: 9);
            FlightButton("Flaps Decrease", "Flaps", ByManifest<VRLever, CLever>, CLever.Prev, i: 9);
            FlightButton("Flaps 1", "Flaps", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 9);
            FlightButton("Flaps 2", "Flaps", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 9);
            FlightButton("Flaps 3", "Flaps", ByManifest<VRLever, CLever>, CLever.Set, 2, i: 9);

            FlightButton("Landing Gear Toggle", "Landing Gear", ByManifest<VRLever, CLever>, CLever.Cycle, i: 13);
            FlightButton("Landing Gear Up", "Landing Gear", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 13);
            FlightButton("Landing Gear Down", "Landing Gear", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 13);

            FlightButton("Brake Lock Toggle", "Brake Locks", ByManifest<VRLever, CLever>, CLever.Cycle, i: 4);
            FlightButton("Brake Lock On", "Brake Locks", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 4);
            FlightButton("Brake Lock Off", "Brake Locks", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 4);

            AddPostUpdateControl("Joystick");
            AddPostUpdateControl("Throttle");
        }

        protected override void CreateAssistControls()
        {
            AssistButton("Master Toggle", "Toggle Flight Assist", ByManifest<VRLever, CLever>, CLever.Cycle, i: 2);
            AssistButton("Master On", "Toggle Flight Assist", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 2);
            AssistButton("Master Off", "Toggle Flight Assist", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 2);

            AssistButton("SAS Roll Toggle", "Toggle Roll Assist", ByManifest<VRLever, CLever>, CLever.Cycle, i: 28);
            AssistButton("SAS Roll On", "Toggle Roll Assist", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 28);
            AssistButton("SAS Roll Off", "Toggle Roll Assist", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 28);

            AssistButton("SAS Yaw Toggle", "Toggle Yaw Assist", ByManifest<VRLever, CLever>, CLever.Cycle, i: 32);
            AssistButton("SAS Yaw On", "Toggle Yaw Assist", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 32);
            AssistButton("SAS Yaw Off", "Toggle Yaw Assist", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 32);

            AssistButton("SAS Pitch Toggle", "Toggle Pitch Assist", ByManifest<VRLever, CLever>, CLever.Cycle, i: 26);
            AssistButton("SAS Pitch On", "Toggle Pitch Assist", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 26);
            AssistButton("SAS Pitch Off", "Toggle Pitch Assist", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 26);

            AssistButton("G-Limiter Toggle", "Toggle G-Limiter", ByManifest<VRLever, CLever>, CLever.Cycle, i: 14);
            AssistButton("G-Limiter On", "Toggle G-Limiter", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 14);
            AssistButton("G-Limiter Off", "Toggle G-Limiter", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 14);
        }

        protected override void CreateNavigationControls()
        {
            NavButton("A/P Nav Mode", "Navigation Mode", ByManifest<VRButton, CButton>, CButton.Use, i: 68);
            NavButton("A/P Spd Hold", "Airspeed Hold", ByManifest<VRButton, CButton>, CButton.Use, i: 89);
            NavButton("A/P Hdg Hold", "Heading Hold", ByManifest<VRButton, CButton>, CButton.Use, i: 18);
            NavButton("A/P Alt Hold", "Altitude Hold", ByManifest<VRButton, CButton>, CButton.Use, i: 6);
            NavButton("A/P Off", "All AP Off", ByManifest<VRButton, CButton>, CButton.Use, i: 81);

            NavButton("A/P Alt Increase", "Adjust AP Altitude", ByType<APKnobAltAdjust, CAltAdjust>, CAltAdjust.Increase);
            NavButton("A/P Alt Decrease", "Adjust AP Altitude", ByType<APKnobAltAdjust, CAltAdjust>, CAltAdjust.Decrease);

            NavButton("A/P Hdg Right", "AP Heading Set", ByType<DashHSI, CHSI>, CHSI.HeadingRight);
            NavButton("A/P Hdg Left", "AP Heading Set", ByType<DashHSI, CHSI>, CHSI.HeadingLeft);

            NavButton("A/P Spd Increase", "Auto Speed Set", ByType<APKnobSpeedDialAdjust, CSpdAdjust>, CSpdAdjust.Increase);
            NavButton("A/P Spd Decrease", "Auto Speed Set", ByType<APKnobSpeedDialAdjust, CSpdAdjust>, CSpdAdjust.Decrease);

            NavButton("A/P Crs Right", "Course Set", ByType<DashHSI, CHSI>, CHSI.CourseRight);
            NavButton("A/P Crs left", "Course Set", ByType<DashHSI, CHSI>, CHSI.CourseLeft);

            NavButton("Clear Waypoint", "Clear Waypoint", ByManifest<VRButton, CButton>, CButton.Use, i: 10);

            AddPostUpdateControl("Adjust AP Altitude");
            AddPostUpdateControl("AP Heading Set");
            AddPostUpdateControl("Auto Speed Set");
            AddPostUpdateControl("Course Set");
        }

        protected override void CreateSystemsControls()
        {
            SystemsButton("Clear Cautions", "Clear Cautions", ByManifest<VRButton, CButton>, CButton.Use, i: 25);

            SystemsButton("Master Arm Toggle", "Master Arm", ByManifest<VRLever, CLever>, CLever.Cycle, i: 23);
            SystemsButton("Master Arm On", "Master Arm", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 23);
            SystemsButton("Master Arm Off", "Master Arm", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 23);

            SystemsButton("Fire Weapon", "Joystick", Joysticks, CJoystick.Trigger, i: 0);
            SystemsButton("Cycle Weapons", "Joystick", Joysticks, CJoystick.MenuButton, i: 0);
            SystemsButton("Fire Countermeasures", "Throttle", ByManifest<VRThrottle, CThrottle>, CThrottle.MenuButton);

            SystemsButton("TGP Toggle", "TGP Power", ByManifest<VRLever, CLever>, CLever.Cycle, i: 31);
            SystemsButton("TGP On", "TGP Power", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 31);
            SystemsButton("TGP Off", "TGP Power", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 31);

            SystemsButton("Engine Left Toggle", "Left Engine", ByManifest<VRLever, CLever>, CLever.Cycle, i: 22);
            SystemsButton("Engine Left On", "Left Engine", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 22);
            SystemsButton("Engine Left Off", "Left Engine", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 22);
            SystemsButton("Engine Right Toggle", "Right Engine", ByManifest<VRLever, CLever>, CLever.Cycle, i: 27);
            SystemsButton("Engine Right On", "Right Engine", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 27);
            SystemsButton("Engine Right Off", "Right Engine", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 27);

            SystemsButton("Main Battery Toggle", "Battery", ByManifest<VRLever, CLever>, CLever.Cycle, i: 3);
            SystemsButton("Main Battery On", "Battery", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 3);
            SystemsButton("Main Battery Off", "Battery", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 3);

            SystemsButton("APU Toggle", "APU Start", ByManifest<VRLever, CLever>, CLever.Cycle, i: 1);
            SystemsButton("APU On", "APU Start", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 1);
            SystemsButton("APU Off", "APU Start", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 1);

            SystemsButton("MWS Toggle", "Missile Warning Power", ByManifest<VRLever, CLever>, CLever.Cycle, i: 24);
            SystemsButton("MWS Prev", "Missile Warning Power", ByManifest<VRLever, CLever>, CLever.Prev, i: 24);
            SystemsButton("MWS Next", "Missile Warning Power", ByManifest<VRLever, CLever>, CLever.Next, i: 24);
            SystemsButton("MWS Menu", "Missile Warning Power", ByManifest<VRLever, CLever>, CLever.Set, 2, i: 24);
            SystemsButton("MWS On", "Missile Warning Power", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 24);
            SystemsButton("MWS Off", "Missile Warning Power", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 24);

            SystemsButton("Jammer Toggle", "Jammer Power", ByManifest<VRLever, CLever>, CLever.Cycle, i: 20);
            SystemsButton("Jammer Prev", "Jammer Power", ByManifest<VRLever, CLever>, CLever.Prev, i: 20);
            SystemsButton("Jammer Next", "Jammer Power", ByManifest<VRLever, CLever>, CLever.Next, i: 20);
            SystemsButton("Jammer Menu", "Jammer Power", ByManifest<VRLever, CLever>, CLever.Set, 2, i: 20);
            SystemsButton("Jammer On", "Jammer Power", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 20);
            SystemsButton("Jammer Off", "Jammer Power", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 20);

            SystemsButton("RWR Toggle", "RWR Power", ByManifest<VRLever, CLever>, CLever.Cycle, i: 29);
            SystemsButton("RWR Prev", "RWR Power", ByManifest<VRLever, CLever>, CLever.Prev, i: 29);
            SystemsButton("RWR Next", "RWR Power", ByManifest<VRLever, CLever>, CLever.Next, i: 29);
            SystemsButton("RWR Menu", "RWR Power", ByManifest<VRLever, CLever>, CLever.Set, 2, i: 29);
            SystemsButton("RWR On", "RWR Power", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 29);
            SystemsButton("RWR Off", "RWR Power", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 29);

            SystemsButton("CMS Dispenser Toggle", "CMS Dispenser", ByManifest<VRLever, CLever>, CLever.Cycle, i: 6);
            SystemsButton("CMS Dispenser Prev", "CMS Dispenser", ByManifest<VRLever, CLever>, CLever.Prev, i: 6);
            SystemsButton("CMS Dispenser Next", "CMS Dispenser", ByManifest<VRLever, CLever>, CLever.Next, i: 6);
            SystemsButton("CMS Dispenser Menu", "CMS Dispenser", ByManifest<VRLever, CLever>, CLever.Set, 2, i: 6);
            SystemsButton("CMS Dispenser On", "CMS Dispenser", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 6);
            SystemsButton("CMS Dispenser Off", "CMS Dispenser", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 6);

            SystemsButton("CMSP Button 1", "Button 1", ByManifest<VRButton, CButton>, CButton.Use, i: 13);
            SystemsButton("CMSP Button 2", "Button 2", ByManifest<VRButton, CButton>, CButton.Use, i: 14);
            SystemsButton("CMSP Button 3", "Button 3", ByManifest<VRButton, CButton>, CButton.Use, i: 15);
            SystemsButton("CMSP Button 4", "Button 4", ByManifest<VRButton, CButton>, CButton.Use, i: 16);

            SystemsButton("CMS Mode Cycle", "CMS Mode", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Cycle, i: 0);
            SystemsButton("CMS Mode Manual", "CMS Mode", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Set, 0, i: 0);
            SystemsButton("CMS Mode Semi", "CMS Mode", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Set, 1, i: 0);
            SystemsButton("CMS Mode Auto", "CMS Mode", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Set, 2, i: 0);
        }

        protected override void CreateHUDControls()
        {
            HUDButton("Helmet Visor Toggle", "Helmet", HelmetController, CHelmet.ToggleVisor);
            HUDButton("Helmet Visor Open", "Helmet", HelmetController, CHelmet.OpenVisor);
            HUDButton("Helmet Visor Closed", "Helmet", HelmetController, CHelmet.CloseVisor);
            HUDButton("Helmet NV Toggle", "Helmet", HelmetController, CHelmet.ToggleNightVision);
            HUDButton("Helmet NV On", "Helmet", HelmetController, CHelmet.EnableNightVision);
            HUDButton("Helmet NV Off", "Helmet", HelmetController, CHelmet.DisableNightVision);

            HUDButton("HMCS Power Toggle", "HMCS Power", ByManifest<VRLever, CLever>, CLever.Cycle, i: 15);
            HUDButton("HMCS Power On", "HMCS Power", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 15);
            HUDButton("HMCS Power Off", "HMCS Power", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 15);

            HUDButton("HUD Power Toggle", "HUD Power", ByManifest<VRLever, CLever>, CLever.Cycle, i: 17);
            HUDButton("HUD Power On", "HUD Power", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 17);
            HUDButton("HUD Power Off", "HUD Power", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 17);

            HUDButton("HUD Color Toggle", "HUD Color Mode", ByManifest<VRLever, CLever>, CLever.Cycle, i: 16);
            HUDButton("HUD Color Night", "HUD Color Mode", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 16);
            HUDButton("HUD Color Day", "HUD Color Mode", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 16);

            HUDAxis("HUD Tint", "HUD Tint", ByManifest<VRTwistKnob, CKnob>, CKnob.Set, i: 5);
            HUDButton("HUD Tint Increase", "HUD Tint", ByManifest<VRTwistKnob, CKnob>, CKnob.Increase, i: 5);
            HUDButton("HUD Tint Decrease", "HUD Tint", ByManifest<VRTwistKnob, CKnob>, CKnob.Decrease, i: 5);

            HUDButton("HUD Declutter Cycle", "HUD Declutter", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Cycle, i: 2);
            HUDButton("HUD Declutter Increase", "HUD Declutter", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Next, i: 2);
            HUDButton("HUD Declutter Decrease", "HUD Declutter", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Prev, i: 2);
            HUDButton("HUD Declutter 1", "HUD Declutter", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Set, 0, i: 2);
            HUDButton("HUD Declutter 2", "HUD Declutter", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Set, 1, i: 2);
            HUDButton("HUD Declutter 3", "HUD Declutter", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Set, 2, i: 2);

            AddPostUpdateControl("HUD Tint");
            AddPostUpdateControl("HUD Color Mode");
        }

        protected override void CreateNumPadControls()
        {
            NumPadButton("1", "1 / Swap Radio Frequency", ByName<VRButton, CButton>, CButton.Use, r: Dash);
            NumPadButton("2", "2 / Set Standby Frequency", ByName<VRButton, CButton>, CButton.Use, r: Dash);
            NumPadButton("3", "3 / Set ILS Frequency", ByName<VRButton, CButton>, CButton.Use, r: Dash);
            NumPadButton("4", "4 / Set AP Altitude", ByName<VRButton, CButton>, CButton.Use, r: Dash);
            NumPadButton("5", "5 / Set AP Heading", ByName<VRButton, CButton>, CButton.Use, r: Dash);
            NumPadButton("6", "6 / Set AP Speed", ByName<VRButton, CButton>, CButton.Use, r: Dash);
            NumPadButton("7", "7 / Swap MFDs", ByName<VRButton, CButton>, CButton.Use, r: Dash);
            NumPadButton("8", "8 / Set TGP Laser Code", ByName<VRButton, CButton>, CButton.Use, r: Dash);
            NumPadButton("9", "9 / Set Seeker Code", ByName<VRButton, CButton>, CButton.Use, r: Dash);
            NumPadButton("0", "0", ByName<VRButton, CButton>, CButton.Use, r: Dash);
            NumPadButton("Enter", "Enter", ByName<VRButton, CButton>, CButton.Use, r: Dash);
            NumPadButton("Clear", "Clear", ByName<VRButton, CButton>, CButton.Use, r: Dash);
        }

        protected override void CreateDisplayControls()
        {
            DisplayButton("SOI Slew Button", "SOI", SOI, CSOI.SlewButton);
            DisplayAxisC("SOI Slew X", "SOI", SOI, CSOI.SlewX);
            DisplayAxisC("SOI Slew Y", "SOI", SOI, CSOI.SlewY);
            DisplayButton("SOI Slew Up", "SOI", SOI, CSOI.SlewUp);
            DisplayButton("SOI Slew Right", "SOI", SOI, CSOI.SlewRight);
            DisplayButton("SOI Slew Down", "SOI", SOI, CSOI.SlewDown);
            DisplayButton("SOI Slew Left", "SOI", SOI, CSOI.SlewLeft);

            DisplayButton("SOI Next", "SOI", SOI, CSOI.Next);
            DisplayButton("SOI Prev", "SOI", SOI, CSOI.Prev);

            DisplayButton("SOI Zoom In", "SOI", SOI, CSOI.ZoomIn);
            DisplayButton("SOI Zoom Out", "SOI", SOI, CSOI.ZoomOut);

            DisplayButton("Fuel Display Cycle", "Fuel Display", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Cycle, i: 1);
            DisplayButton("Fuel Display Main", "Fuel Display", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Set, 0, i: 1);
            DisplayButton("Fuel Display Internal", "Fuel Display", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Set, 1, i: 1);
            DisplayButton("Fuel Display External", "Fuel Display", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Set, 2, i: 1);

            DisplayAxis("MFD Brightness", "MFD Brightness (Front)", ByManifest<VRTwistKnob, CKnob>, CKnob.Set, i: 7);
            DisplayButton("MFD Brightness Increase", "MFD Brightness (Front)", ByManifest<VRTwistKnob, CKnob>, CKnob.Increase, i: 7);
            DisplayButton("MFD Brightness Decrease", "MFD Brightness (Front)", ByManifest<VRTwistKnob, CKnob>, CKnob.Decrease, i: 7);

            DisplayButton("MFD Left Toggle", "MFD Left", MFD, CMFD.PowerToggle, i: 0);
            DisplayButton("MFD Left On", "MFD Left", MFD, CMFD.PowerOn, i: 0);
            DisplayButton("MFD Left Off", "MFD Left", MFD, CMFD.PowerOff, i: 0);
            DisplayButton("MFD Left L1", "MFD Left", MFD, CMFD.Press, (int)MFDButtons.L1, i: 0);
            DisplayButton("MFD Left L2", "MFD Left", MFD, CMFD.Press, (int)MFDButtons.L2, i: 0);
            DisplayButton("MFD Left L3", "MFD Left", MFD, CMFD.Press, (int)MFDButtons.L3, i: 0);
            DisplayButton("MFD Left L4", "MFD Left", MFD, CMFD.Press, (int)MFDButtons.L4, i: 0);
            DisplayButton("MFD Left L5", "MFD Left", MFD, CMFD.Press, (int)MFDButtons.L5, i: 0);
            DisplayButton("MFD Left R1", "MFD Left", MFD, CMFD.Press, (int)MFDButtons.R1, i: 0);
            DisplayButton("MFD Left R2", "MFD Left", MFD, CMFD.Press, (int)MFDButtons.R2, i: 0);
            DisplayButton("MFD Left R3", "MFD Left", MFD, CMFD.Press, (int)MFDButtons.R3, i: 0);
            DisplayButton("MFD Left R4", "MFD Left", MFD, CMFD.Press, (int)MFDButtons.R4, i: 0);
            DisplayButton("MFD Left R5", "MFD Left", MFD, CMFD.Press, (int)MFDButtons.R5, i: 0);
            DisplayButton("MFD Left T1", "MFD Left", MFD, CMFD.Press, (int)MFDButtons.T1Home, i: 0);
            DisplayButton("MFD Left T2", "MFD Left", MFD, CMFD.Press, (int)MFDButtons.T2, i: 0);
            DisplayButton("MFD Left T3", "MFD Left", MFD, CMFD.Press, (int)MFDButtons.T3, i: 0);
            DisplayButton("MFD Left T4", "MFD Left", MFD, CMFD.Press, (int)MFDButtons.T4, i: 0);
            DisplayButton("MFD Left T5", "MFD Left", MFD, CMFD.Press, (int)MFDButtons.T5, i: 0);
            DisplayButton("MFD Left B1", "MFD Left", MFD, CMFD.Press, (int)MFDButtons.B1, i: 0);
            DisplayButton("MFD Left B2", "MFD Left", MFD, CMFD.Press, (int)MFDButtons.B2, i: 0);
            DisplayButton("MFD Left B3", "MFD Left", MFD, CMFD.Press, (int)MFDButtons.B3, i: 0);
            DisplayButton("MFD Left B4", "MFD Left", MFD, CMFD.Press, (int)MFDButtons.B4, i: 0);
            DisplayButton("MFD Left B5", "MFD Left", MFD, CMFD.Press, (int)MFDButtons.B5, i: 0);

            DisplayButton("MFD Right Toggle", "MFD Right", MFD, CMFD.PowerToggle, i: 1);
            DisplayButton("MFD Right On", "MFD Right", MFD, CMFD.PowerOn, i: 1);
            DisplayButton("MFD Right Off", "MFD Right", MFD, CMFD.PowerOff, i: 1);
            DisplayButton("MFD Right L1", "MFD Right", MFD, CMFD.Press, (int)MFDButtons.L1, i: 1);
            DisplayButton("MFD Right L2", "MFD Right", MFD, CMFD.Press, (int)MFDButtons.L2, i: 1);
            DisplayButton("MFD Right L3", "MFD Right", MFD, CMFD.Press, (int)MFDButtons.L3, i: 1);
            DisplayButton("MFD Right L4", "MFD Right", MFD, CMFD.Press, (int)MFDButtons.L4, i: 1);
            DisplayButton("MFD Right L5", "MFD Right", MFD, CMFD.Press, (int)MFDButtons.L5, i: 1);
            DisplayButton("MFD Right R1", "MFD Right", MFD, CMFD.Press, (int)MFDButtons.R1, i: 1);
            DisplayButton("MFD Right R2", "MFD Right", MFD, CMFD.Press, (int)MFDButtons.R2, i: 1);
            DisplayButton("MFD Right R3", "MFD Right", MFD, CMFD.Press, (int)MFDButtons.R3, i: 1);
            DisplayButton("MFD Right R4", "MFD Right", MFD, CMFD.Press, (int)MFDButtons.R4, i: 1);
            DisplayButton("MFD Right R5", "MFD Right", MFD, CMFD.Press, (int)MFDButtons.R5, i: 1);
            DisplayButton("MFD Right T1", "MFD Right", MFD, CMFD.Press, (int)MFDButtons.T1Home, i: 1);
            DisplayButton("MFD Right T2", "MFD Right", MFD, CMFD.Press, (int)MFDButtons.T2, i: 1);
            DisplayButton("MFD Right T3", "MFD Right", MFD, CMFD.Press, (int)MFDButtons.T3, i: 1);
            DisplayButton("MFD Right T4", "MFD Right", MFD, CMFD.Press, (int)MFDButtons.T4, i: 1);
            DisplayButton("MFD Right T5", "MFD Right", MFD, CMFD.Press, (int)MFDButtons.T5, i: 1);
            DisplayButton("MFD Right B1", "MFD Right", MFD, CMFD.Press, (int)MFDButtons.B1, i: 1);
            DisplayButton("MFD Right B2", "MFD Right", MFD, CMFD.Press, (int)MFDButtons.B2, i: 1);
            DisplayButton("MFD Right B3", "MFD Right", MFD, CMFD.Press, (int)MFDButtons.B3, i: 1);
            DisplayButton("MFD Right B4", "MFD Right", MFD, CMFD.Press, (int)MFDButtons.B4, i: 1);
            DisplayButton("MFD Right B5", "MFD Right", MFD, CMFD.Press, (int)MFDButtons.B5, i: 1);

            AddPostUpdateControl("SOI");
            AddPostUpdateControl("MFD Brightness (Front)");
        }

        protected override void CreateRadioControls()
        {
            RadioButton("Radio Transmit", "Radio", ByType<CockpitTeamRadioManager, CRadio>, CRadio.Transmit);

            RadioButton("Radio Channel Cycle", "Radio Channel (Front)", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Cycle, i: 5);
            RadioButton("Radio Channel Team", "Radio Channel (Front)", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Set, 0, i: 5);
            RadioButton("Radio Channel Freq", "Radio Channel (Front)", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Set, 1, i: 5);
            RadioButton("Radio Channel Global", "Radio Channel (Front)", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Set, 2, i: 5);

            RadioButton("Radio Mode Cycle", "Radio Mode (Rear)", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Cycle, i: 6);
            RadioButton("Radio Mode Next", "Radio Mode (Rear)", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Next, i: 6);
            RadioButton("Radio Mode Prev", "Radio Mode (Rear)", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Prev, i: 6);
            RadioButton("Radio Mode Hot Mic", "Radio Mode (Rear)", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Set, 0, i: 6);
            RadioButton("Radio Mode PTT", "Radio Mode (Rear)", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Set, 1, i: 6);
            RadioButton("Radio Mode Off", "Radio Mode (Rear)", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Set, 2, i: 6);

            RadioAxis("Radio Volume", "Command Radio Volume (Front)", ByManifest<VRTwistKnob, CKnob>, CKnob.Set, i: 2);
            RadioButton("Radio Volume Increase", "Command Radio Volume (Front)", ByManifest<VRTwistKnob, CKnob>, CKnob.Increase, i: 2);
            RadioButton("Radio Volume Decrease", "Command Radio Volume (Front)", ByManifest<VRTwistKnob, CKnob>, CKnob.Decrease, i: 2);

            RadioAxis("Radio Team Volume", "Team Radio Volume", ByName<VRTwistKnob, CKnob>, CKnob.Set, n: true);
            RadioButton("Radio Team Volume Increase", "Team Radio Volume", ByName<VRTwistKnob, CKnob>, CKnob.Increase, n: true);
            RadioButton("Radio Team Volume Decrease", "Team Radio Volume", ByName<VRTwistKnob, CKnob>, CKnob.Decrease, n: true);

            AddPostUpdateControl("Command Radio Volume (Front)");
            AddPostUpdateControl("Team Radio Volume");
        }

        protected override void CreateMusicControls()
        {
            MusicButton("Music Play/Pause", "Play/Pause", ByManifest<VRButton, CButton>, CButton.Use, i: 85);
            MusicButton("Music Next", "Next Song", ByManifest<VRButton, CButton>, CButton.Use, i: 69);
            MusicButton("Music Previous", "Prev Song", ByManifest<VRButton, CButton>, CButton.Use, i: 82);
            MusicAxis("Music Volume", "Radio Volume", ByManifest<VRTwistKnob, CKnob>, CKnob.Set, i: 8);
            MusicButton("Music Volume Up", "Radio Volume", ByManifest<VRTwistKnob, CKnob>, CKnob.Increase, i: 8);
            MusicButton("Music Volume Down", "Radio Volume", ByManifest<VRTwistKnob, CKnob>, CKnob.Decrease, i: 8);

            AddPostUpdateControl("Radio Volume");
        }

        protected override void CreateLightsControls()
        {
            LightsButton("Interior Lights Toggle", "Interior Lights", ByManifest<VRLever, CLever>, CLever.Cycle, i: 19);
            LightsButton("Interior Lights On", "Interior Lights", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 19);
            LightsButton("Interior Lights Off", "Interior Lights", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 19);

            LightsButton("Instrument Lights Toggle", "Instrument Lights", ByManifest<VRLever, CLever>, CLever.Cycle, i: 18);
            LightsButton("Instrument Lights On", "Instrument Lights", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 18);
            LightsButton("Instrument Lights Off", "Instrument Lights", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 18);
            LightsAxis("Instrument Brightness", "Instrument Brightness", ByManifest<VRTwistKnob, CKnob>, CKnob.Set, i: 6);
            LightsButton("Instrument Brightness Increase", "Instrument Brightness", ByManifest<VRTwistKnob, CKnob>, CKnob.Increase, i: 6);
            LightsButton("Instrument Brightness Decrease", "Instrument Brightness", ByManifest<VRTwistKnob, CKnob>, CKnob.Decrease, i: 6);

            LightsButton("Nav Lights Toggle", "Nav Lights", ByManifest<VRLever, CLever>, CLever.Cycle, i: 25);
            LightsButton("Nav Lights On", "Nav Lights", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 25);
            LightsButton("Nav Lights Off", "Nav Lights", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 25);

            LightsButton("Formation Lights Toggle", "Formation Lights", ByName<VRLever, CLever>, CLever.Cycle);
            LightsButton("Formation Lights On", "Formation Lights", ByName<VRLever, CLever>, CLever.Set, 1);
            LightsButton("Formation Lights Off", "Formation Lights", ByName<VRLever, CLever>, CLever.Set, 0);

            LightsButton("Strobe Lights Toggle", "Strobe Lights", ByManifest<VRLever, CLever>, CLever.Cycle, i: 30);
            LightsButton("Strobe Lights On", "Strobe Lights", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 30);
            LightsButton("Strobe Lights Off", "Strobe Lights", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 30);

            LightsButton("Landing Lights Toggle", "Landing Lights", ByManifest<VRLever, CLever>, CLever.Cycle, i: 21);
            LightsButton("Landing Lights On", "Landing Lights", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 21);
            LightsButton("Landing Lights Off", "Landing Lights", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 21);

            AddPostUpdateControl("Instrument Brightness");
        }

        protected override void CreateMiscControls()
        {
            MiscButton("Canopy Toggle", "Canopy", ByManifest<VRLever, CLever>, CLever.Cycle, i: 5);
            MiscButton("Canopy Open", "Canopy", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 5);
            MiscButton("Canopy Close", "Canopy", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 5);

            MiscButton("Raise Seat", "Raise Seat", ByManifest<VRButton, CButton>, CButton.Use, i: 86);
            MiscButton("Lower Seat", "Lower Seat", ByManifest<VRButton, CButton>, CButton.Use, i: 24);
            MiscButton("Eject", "Eject", ByType<EjectHandle, CEject>, CEject.Pull);

            MiscButton("Fuel Port Toggle", "Fuel Port", ByManifest<VRLever, CLever>, CLever.Cycle, i: 12);
            MiscButton("Fuel Port Open", "Fuel Port", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 12);
            MiscButton("Fuel Port Close", "Fuel Port", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 12);

            MiscButton("Fuel Dump Toggle", "Switch Cover (Fuel Dump)", ByManifest<VRLever, CLeverCovered>, CLeverCovered.Cycle, i: 7);
            MiscButton("Fuel Dump On", "Switch Cover (Fuel Dump)", ByManifest<VRLever, CLeverCovered>, CLeverCovered.Set, 1, i: 7);
            MiscButton("Fuel Dump Off", "Switch Cover (Fuel Dump)", ByManifest<VRLever, CLeverCovered>, CLeverCovered.Set, 0, i: 7);

            MiscButton("Jettison Execute", "Switch Cover (Jettison)", ByManifest<VRLever, CButtonCovered>, CButtonCovered.Use, i: 8);
            MiscButton("Jettison Mark All", "Jettison All", ByManifest<VRButton, CButton>, CButton.Use, i: 20);
            MiscButton("Jettison Mark Empty", "Jettison Empty", ByManifest<VRButton, CButton>, CButton.Use, i: 21);
            MiscButton("Jettison Mark Ext. Tanks", "Jettison Ext Tanks", ByManifest<VRButton, CButton>, CButton.Use, i: 22);
            MiscButton("Jettison Clear Marks", "Clear Jettison Marks", ByManifest<VRButton, CButton>, CButton.Use, i: 8);
            MiscButton("Jettison Emergency", "Jettison Emergency", ByType<VRButton, CButton>, CButton.Use, c: false, r: JettisonAll);
        }
    }
}