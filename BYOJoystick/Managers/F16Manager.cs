using BYOJoystick.Controls;
using BYOJoystick.Managers.Base;
using VTOLVR.DLC.EW;
using VTOLVR.Multiplayer;
using MFDButtons = MFD.MFDButtons;

namespace BYOJoystick.Managers
{
    public class F16Manager : Manager
    {
        public override string GameName    => "F-16";
        public override string ShortName   => "F16";
        public override bool   IsMulticrew => false;

        private static string Dash           => "Local/DashCanvas";
        private static string SideJoystick   => "Local/ViperStick";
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

            FlightButton("Flaps Cycle", "Flaps", ByManifest<VRLever, CLever>, CLever.Cycle, i: 8);
            FlightButton("Flaps Increase", "Flaps", ByManifest<VRLever, CLever>, CLever.Next, i: 8);
            FlightButton("Flaps Decrease", "Flaps", ByManifest<VRLever, CLever>, CLever.Prev, i: 8);
            FlightButton("Flaps 1", "Flaps", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 8);
            FlightButton("Flaps 2", "Flaps", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 8);
            FlightButton("Flaps 3", "Flaps", ByManifest<VRLever, CLever>, CLever.Set, 2, i: 8);

            FlightButton("Landing Gear Toggle", "Landing Gear", ByManifest<VRLever, CLever>, CLever.Cycle, i: 14);
            FlightButton("Landing Gear Up", "Landing Gear", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 14);
            FlightButton("Landing Gear Down", "Landing Gear", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 14);

            FlightButton("Brake Lock Toggle", "Parking Brake", ByManifest<VRLever, CLever>, CLever.Cycle, i: 15);
            FlightButton("Brake Lock On", "Parking Brake", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 15);
            FlightButton("Brake Lock Off", "Parking Brake", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 15);

            FlightButton("Arrestor Hook Toggle", "Emergency Hook", ByName<VRLever, CLever>, CLever.Cycle, r: Dash);
            FlightButton("Arrestor Hook Extend", "Emergency Hook", ByName<VRLever, CLever>, CLever.Set, 1, r: Dash);
            FlightButton("Arrestor Hook Retract", "Emergency Hook", ByName<VRLever, CLever>, CLever.Set, 0, r: Dash);

            AddPostUpdateControl("Joystick");
            AddPostUpdateControl("Throttle");
        }

        protected override void CreateAssistControls()
        {
            AssistButton("G-Limiter Toggle", "G-Limiter", ByName<VRLever, CLever>, CLever.Cycle, r: Dash);
            AssistButton("G-Limiter On", "G-Limiter", ByManifest<VRLever, CLever>, CLever.Set, 1, r: Dash);
            AssistButton("G-Limiter Off", "G-Limiter", ByManifest<VRLever, CLever>, CLever.Set, 0, r: Dash);
        }

        protected override void CreateNavigationControls()
        {
            NavButton("A/P Nav Mode", "Navigation Mode", ByManifest<VRButton, CButton>, CButton.Use, i: 7);
            NavButton("A/P Spd Hold", "Airspeed Hold", ByManifest<VRButton, CButton>, CButton.Use, i: 5);
            NavButton("A/P Hdg Hold", "Heading Hold", ByManifest<VRButton, CButton>, CButton.Use, i: 3);
            NavButton("A/P Alt Hold", "Altitude Hold", ByManifest<VRButton, CButton>, CButton.Use, i: 4);
            NavButton("A/P Off", "All AP Off", ByManifest<VRButton, CButton>, CButton.Use, i: 6);

            NavButton("A/P Alt Increase", "Adjust AP Altitude", ByType<APKnobAltAdjust, CAltAdjust>, CAltAdjust.Increase);
            NavButton("A/P Alt Decrease", "Adjust AP Altitude", ByType<APKnobAltAdjust, CAltAdjust>, CAltAdjust.Decrease);

            NavButton("A/P Hdg Right", "AP Heading Set", ByType<DashHSI, CHSI>, CHSI.HeadingRight);
            NavButton("A/P Hdg Left", "AP Heading Set", ByType<DashHSI, CHSI>, CHSI.HeadingLeft);

            NavButton("A/P Spd Increase", "Auto Speed Set", ByType<APKnobSpeedDialAdjust, CSpdAdjust>, CSpdAdjust.Increase);
            NavButton("A/P Spd Decrease", "Auto Speed Set", ByType<APKnobSpeedDialAdjust, CSpdAdjust>, CSpdAdjust.Decrease);

            NavButton("A/P Crs Right", "Course Set", ByType<DashHSI, CHSI>, CHSI.CourseRight);
            NavButton("A/P Crs left", "Course Set", ByType<DashHSI, CHSI>, CHSI.CourseLeft);

            NavButton("Altitude Mode Toggle", "Toggle Altitude Mode", ByManifest<VRButton, CButton>, CButton.Use, i: 1);
            NavButton("Clear Waypoint", "Clear Waypoint", ByManifest<VRButton, CButton>, CButton.Use, i: 2);

            AddPostUpdateControl("Adjust AP Altitude");
            AddPostUpdateControl("AP Heading Set");
            AddPostUpdateControl("Auto Speed Set");
            AddPostUpdateControl("Course Set");
        }

        protected override void CreateSystemsControls()
        {
            SystemsButton("Clear Cautions", "Clear Cautions", ByManifest<VRButton, CButton>, CButton.Use, i: 0);

            SystemsButton("Master Arm Toggle", "Master Arm", ByManifest<VRLever, CLever>, CLever.Cycle, i: 17);
            SystemsButton("Master Arm On", "Master Arm", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 17);
            SystemsButton("Master Arm Off", "Master Arm", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 17);

            SystemsButton("Fire Weapon", "Joystick", Joysticks, CJoystick.Trigger, i: 0);
            SystemsButton("Cycle Weapons", "Joystick", Joysticks, CJoystick.MenuButton, i: 0);
            SystemsButton("Fire Countermeasures", "Throttle", ByManifest<VRThrottle, CThrottle>, CThrottle.MenuButton);

            SystemsButton("Flares Toggle", "Toggle Flares", ByManifest<VRLever, CLever>, CLever.Cycle, i: 10);
            SystemsButton("Flares On", "Toggle Flares", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 10);
            SystemsButton("Flares Off", "Toggle Flares", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 10);

            SystemsButton("Chaff Toggle", "Toggle Chaff", ByManifest<VRLever, CLever>, CLever.Cycle, i: 9);
            SystemsButton("Chaff On", "Toggle Chaff", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 9);
            SystemsButton("Chaff Off", "Toggle Chaff", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 9);

            SystemsButton("Jammer Toggle", "Toggle Jammer", ByManifest<VRLever, CLever>, CLever.Cycle, i: 25);
            SystemsButton("Jammer On", "Toggle Jammer", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 25);
            SystemsButton("Jammer Off", "Toggle Jammer", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 25);

            SystemsButton("Engine Toggle", "Switch Cover (Engine)", ByManifest<VRLever, CLeverCovered>, CLeverCovered.Cycle, i: 3);
            SystemsButton("Engine On", "Switch Cover (Engine)", ByManifest<VRLever, CLeverCovered>, CLeverCovered.Set, 1, i: 3);
            SystemsButton("Engine Off", "Switch Cover (Engine)", ByManifest<VRLever, CLeverCovered>, CLeverCovered.Set, 0, i: 3);

            SystemsButton("Main Battery Toggle", "Main Battery", ByManifest<VRLever, CLever>, CLever.Cycle, i: 6);
            SystemsButton("Main Battery On", "Main Battery", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 6);
            SystemsButton("Main Battery Off", "Main Battery", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 6);

            SystemsButton("JFS Starter Start 1", "JFS Starter", ByManifest<VRLever, CLever>, CLever.Set, 2, i: 19);
            SystemsButton("JFS Starter Start 2", "JFS Starter", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 19);
            SystemsButton("JFS Starter Off", "JFS Starter", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 19);

            SystemsButton("Radar Power Toggle", "Radar Power", ByManifest<VRLever, CLever>, CLever.Cycle, i: 16);
            SystemsButton("Radar Power On", "Radar Power", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 16);
            SystemsButton("Radar Power Off", "Radar Power", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 16);

            SystemsButton("TGP Toggle", "TGP Power", ByManifest<VRLever, CLever>, CLever.Cycle, i: 22);
            SystemsButton("TGP On", "TGP Power", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 22);
            SystemsButton("TGP Off", "TGP Power", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 22);

            SystemsButton("DED Toggle", "DED Power", ByManifest<VRLever, CLever>, CLever.Cycle, i: 21);
            SystemsButton("DED On", "DED Power", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 21);
            SystemsButton("DED Off", "DED Power", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 21);

            SystemsButton("RWR Toggle", "RWR Power", ByManifest<VRLever, CLever>, CLever.Cycle, i: 23);
            SystemsButton("RWR On", "RWR Power", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 23);
            SystemsButton("RWR Off", "RWR Power", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 23);

            SystemsButton("Arming Mode AA", "Air To Air Master Mode", ByName<VRButton, CButton>, CButton.Use, r: Dash);
            SystemsButton("Arming Mode AG", "Air To Ground Master Mode", ByName<VRButton, CButton>, CButton.Use, r: Dash);

            SystemsButton("ECM Mode Toggle", "ECM Mode", ByName<VRLever, CLever>, CLever.Cycle, r: Dash);
            SystemsButton("ECM Mode Prev", "ECM Mode", ByName<VRLever, CLever>, CLever.Next, r: Dash);
            SystemsButton("ECM Mode Next", "ECM Mode", ByName<VRLever, CLever>, CLever.Prev, r: Dash);
            SystemsButton("ECM Mode 1", "ECM Mode", ByName<VRLever, CLever>, CLever.Set, 2, r: Dash);
            SystemsButton("ECM Mode 2", "ECM Mode", ByName<VRLever, CLever>, CLever.Set, 1, r: Dash);
            SystemsButton("ECM Mode 3", "ECM Mode", ByName<VRLever, CLever>, CLever.Set, 0, r: Dash);
        }

        protected override void CreateHUDControls()
        {
            HUDButton("Helmet Visor Toggle", "Helmet", HelmetController, CHelmet.ToggleVisor);
            HUDButton("Helmet Visor Open", "Helmet", HelmetController, CHelmet.OpenVisor);
            HUDButton("Helmet Visor Closed", "Helmet", HelmetController, CHelmet.CloseVisor);
            HUDButton("Helmet NV Toggle", "Helmet", HelmetController, CHelmet.ToggleNightVision);
            HUDButton("Helmet NV On", "Helmet", HelmetController, CHelmet.EnableNightVision);
            HUDButton("Helmet NV Off", "Helmet", HelmetController, CHelmet.DisableNightVision);

            HUDButton("HMCS Power Toggle", "HMCS Power", ByManifest<VRLever, CLever>, CLever.Cycle, i: 1);
            HUDButton("HMCS Power On", "HMCS Power", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 1);
            HUDButton("HMCS Power Off", "HMCS Power", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 1);

            HUDButton("HUD Power Toggle", "HUD Power", ByManifest<VRLever, CLever>, CLever.Cycle, i: 0);
            HUDButton("HUD Power On", "HUD Power", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 0);
            HUDButton("HUD Power Off", "HUD Power", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 0);

            HUDAxis("HUD Tint", "HUD Tint", ByManifest<VRTwistKnob, CKnob>, CKnob.Set, i: 0);
            HUDButton("HUD Tint Increase", "HUD Tint", ByManifest<VRTwistKnob, CKnob>, CKnob.Increase, i: 0);
            HUDButton("HUD Tint Decrease", "HUD Tint", ByManifest<VRTwistKnob, CKnob>, CKnob.Decrease, i: 0);

            AddPostUpdateControl("HUD Tint");
        }

        protected override void CreateNumPadControls()
        {
            NumPadButton("1", "1 / Swap Radio Frequency", ByName<VRButton, CButton>, CButton.Use, r: Dash);
            NumPadButton("2", "2 / Set Low Altitude Warning", ByName<VRButton, CButton>, CButton.Use, r: Dash);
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

            DisplayAxis("MFD Brightness", "MFD Brightness", ByManifest<VRTwistKnob, CKnob>, CKnob.Set, i: 2);
            DisplayButton("MFD Brightness Increase", "MFD Brightness", ByManifest<VRTwistKnob, CKnob>, CKnob.Increase, i: 2);
            DisplayButton("MFD Brightness Decrease", "MFD Brightness", ByManifest<VRTwistKnob, CKnob>, CKnob.Decrease, i: 2);

            DisplayButton("MFD Toggle", "MFD Power", ByManifest<VRLever, CLever>, CLever.Cycle, i: 20);
            DisplayButton("MFD On", "MFD Power", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 20);
            DisplayButton("MFD Off", "MFD Power", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 20);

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

            DisplayButton("MFD Right L1", "MFD Right", MFD, CMFD.Press, (int)MFDButtons.L1, i: 2);
            DisplayButton("MFD Right L2", "MFD Right", MFD, CMFD.Press, (int)MFDButtons.L2, i: 2);
            DisplayButton("MFD Right L3", "MFD Right", MFD, CMFD.Press, (int)MFDButtons.L3, i: 2);
            DisplayButton("MFD Right L4", "MFD Right", MFD, CMFD.Press, (int)MFDButtons.L4, i: 2);
            DisplayButton("MFD Right L5", "MFD Right", MFD, CMFD.Press, (int)MFDButtons.L5, i: 2);
            DisplayButton("MFD Right R1", "MFD Right", MFD, CMFD.Press, (int)MFDButtons.R1, i: 2);
            DisplayButton("MFD Right R2", "MFD Right", MFD, CMFD.Press, (int)MFDButtons.R2, i: 2);
            DisplayButton("MFD Right R3", "MFD Right", MFD, CMFD.Press, (int)MFDButtons.R3, i: 2);
            DisplayButton("MFD Right R4", "MFD Right", MFD, CMFD.Press, (int)MFDButtons.R4, i: 2);
            DisplayButton("MFD Right R5", "MFD Right", MFD, CMFD.Press, (int)MFDButtons.R5, i: 2);
            DisplayButton("MFD Right T1", "MFD Right", MFD, CMFD.Press, (int)MFDButtons.T1Home, i: 2);
            DisplayButton("MFD Right T2", "MFD Right", MFD, CMFD.Press, (int)MFDButtons.T2, i: 2);
            DisplayButton("MFD Right T3", "MFD Right", MFD, CMFD.Press, (int)MFDButtons.T3, i: 2);
            DisplayButton("MFD Right T4", "MFD Right", MFD, CMFD.Press, (int)MFDButtons.T4, i: 2);
            DisplayButton("MFD Right T5", "MFD Right", MFD, CMFD.Press, (int)MFDButtons.T5, i: 2);
            DisplayButton("MFD Right B1", "MFD Right", MFD, CMFD.Press, (int)MFDButtons.B1, i: 2);
            DisplayButton("MFD Right B2", "MFD Right", MFD, CMFD.Press, (int)MFDButtons.B2, i: 2);
            DisplayButton("MFD Right B3", "MFD Right", MFD, CMFD.Press, (int)MFDButtons.B3, i: 2);
            DisplayButton("MFD Right B4", "MFD Right", MFD, CMFD.Press, (int)MFDButtons.B4, i: 2);
            DisplayButton("MFD Right B5", "MFD Right", MFD, CMFD.Press, (int)MFDButtons.B5, i: 2);

            DisplayButton("MFD Center L1", "MFD Center", MFD, CMFD.Press, (int)MFDButtons.L1, i: 1);
            DisplayButton("MFD Center L2", "MFD Center", MFD, CMFD.Press, (int)MFDButtons.L2, i: 1);
            DisplayButton("MFD Center L3", "MFD Center", MFD, CMFD.Press, (int)MFDButtons.L3, i: 1);
            DisplayButton("MFD Center L4", "MFD Center", MFD, CMFD.Press, (int)MFDButtons.L4, i: 1);
            DisplayButton("MFD Center L5", "MFD Center", MFD, CMFD.Press, (int)MFDButtons.L5, i: 1);
            DisplayButton("MFD Center R1", "MFD Center", MFD, CMFD.Press, (int)MFDButtons.R1, i: 1);
            DisplayButton("MFD Center R2", "MFD Center", MFD, CMFD.Press, (int)MFDButtons.R2, i: 1);
            DisplayButton("MFD Center R3", "MFD Center", MFD, CMFD.Press, (int)MFDButtons.R3, i: 1);
            DisplayButton("MFD Center R4", "MFD Center", MFD, CMFD.Press, (int)MFDButtons.R4, i: 1);
            DisplayButton("MFD Center R5", "MFD Center", MFD, CMFD.Press, (int)MFDButtons.R5, i: 1);
            DisplayButton("MFD Center T1", "MFD Center", MFD, CMFD.Press, (int)MFDButtons.T1Home, i: 1);
            DisplayButton("MFD Center T2", "MFD Center", MFD, CMFD.Press, (int)MFDButtons.T2, i: 1);
            DisplayButton("MFD Center T3", "MFD Center", MFD, CMFD.Press, (int)MFDButtons.T3, i: 1);
            DisplayButton("MFD Center T4", "MFD Center", MFD, CMFD.Press, (int)MFDButtons.T4, i: 1);
            DisplayButton("MFD Center T5", "MFD Center", MFD, CMFD.Press, (int)MFDButtons.T5, i: 1);
            DisplayButton("MFD Center B1", "MFD Center", MFD, CMFD.Press, (int)MFDButtons.B1, i: 1);
            DisplayButton("MFD Center B2", "MFD Center", MFD, CMFD.Press, (int)MFDButtons.B2, i: 1);
            DisplayButton("MFD Center B3", "MFD Center", MFD, CMFD.Press, (int)MFDButtons.B3, i: 1);
            DisplayButton("MFD Center B4", "MFD Center", MFD, CMFD.Press, (int)MFDButtons.B4, i: 1);
            DisplayButton("MFD Center B5", "MFD Center", MFD, CMFD.Press, (int)MFDButtons.B5, i: 1);

            AddPostUpdateControl("MFD Brightness");
            AddPostUpdateControl("SOI");
        }

        protected override void CreateRadioControls()
        {
            RadioButton("Radio Transmit", "Radio", ByType<CockpitTeamRadioManager, CRadio>, CRadio.Transmit);

            RadioButton("Radio Channel Cycle", "Radio Channel", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Cycle, i: 6);
            RadioButton("Radio Channel Team", "Radio Channel", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Set, 0, i: 6);
            RadioButton("Radio Channel Freq", "Radio Channel", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Set, 1, i: 6);
            RadioButton("Radio Channel Global", "Radio Channel", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Set, 2, i: 6);

            RadioButton("Radio Mode Cycle", "Radio Mode", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Cycle, i: 5);
            RadioButton("Radio Mode Next", "Radio Mode", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Next, i: 5);
            RadioButton("Radio Mode Prev", "Radio Mode", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Prev, i: 5);
            RadioButton("Radio Mode Hot Mic", "Radio Mode", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Set, 0, i: 5);
            RadioButton("Radio Mode PTT", "Radio Mode", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Set, 1, i: 5);
            RadioButton("Radio Mode Off", "Radio Mode", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Set, 2, i: 5);

            RadioAxis("Radio Volume", "Comm Radio Volume", ByManifest<VRTwistKnob, CKnob>, CKnob.Set, i: 7);
            RadioButton("Radio Volume Increase", "Comm Radio Volume", ByManifest<VRTwistKnob, CKnob>, CKnob.Increase, i: 7);
            RadioButton("Radio Volume Decrease", "Comm Radio Volume", ByManifest<VRTwistKnob, CKnob>, CKnob.Decrease, i: 7);

            RadioAxis("Radio Team Volume", "Team Radio Volume", ByName<VRTwistKnob, CKnob>, CKnob.Set, n: true);
            RadioButton("Radio Team Volume Increase", "Team Radio Volume", ByName<VRTwistKnob, CKnob>, CKnob.Increase, n: true);
            RadioButton("Radio Team Volume Decrease", "Team Radio Volume", ByName<VRTwistKnob, CKnob>, CKnob.Decrease, n: true);

            RadioButton("Set COM1 Frequency", "COM1", ByName<VRButton, CButton>, CButton.Use, r: Dash);
            RadioButton("Set COM2 Frequency", "COM2", ByName<VRButton, CButton>, CButton.Use, r: Dash);

            AddPostUpdateControl("Comm Radio Volume");
            AddPostUpdateControl("Team Radio Volume");
        }

        protected override void CreateMusicControls()
        {
            MusicButton("Music Play/Pause", "Play/Pause", ByManifest<VRButton, CButton>, CButton.Use, i: 63);
            MusicButton("Music Next", "Next Song", ByManifest<VRButton, CButton>, CButton.Use, i: 62);
            MusicButton("Music Previous", "Prev Song", ByManifest<VRButton, CButton>, CButton.Use, i: 61);
            MusicAxis("Music Volume", "Radio Volume", ByManifest<VRTwistKnob, CKnob>, CKnob.Set, i: 8);
            MusicButton("Music Volume Up", "Radio Volume", ByManifest<VRTwistKnob, CKnob>, CKnob.Increase, i: 8);
            MusicButton("Music Volume Down", "Radio Volume", ByManifest<VRTwistKnob, CKnob>, CKnob.Decrease, i: 8);

            AddPostUpdateControl("Radio Volume");
        }

        protected override void CreateLightsControls()
        {
            LightsButton("Interior Lights Toggle", "Flood Lights", ByName<VRTwistKnobInt, CKnobInt>, CKnobInt.Cycle);
            LightsButton("Interior Lights On", "Flood Lights", ByName<VRTwistKnobInt, CKnobInt>, CKnobInt.Set, 1);
            LightsButton("Interior Lights Off", "Flood Lights", ByName<VRTwistKnobInt, CKnobInt>, CKnobInt.Set, 0);

            LightsButton("Instrument Lights Toggle", "Instrument Lights", ByName<VRTwistKnobInt, CKnobInt>, CKnobInt.Cycle);
            LightsButton("Instrument Lights On", "Instrument Lights", ByName<VRTwistKnobInt, CKnobInt>, CKnobInt.Set, 1);
            LightsButton("Instrument Lights Off", "Instrument Lights", ByName<VRTwistKnobInt, CKnobInt>, CKnobInt.Set, 0);
            LightsAxis("Instrument Brightness", "Instrument Brightness", ByName<VRTwistKnob, CKnob>, CKnob.Set);
            LightsButton("Instrument Brightness Increase", "Instrument Brightness", ByName<VRTwistKnob, CKnob>, CKnob.Increase);
            LightsButton("Instrument Brightness Decrease", "Instrument Brightness", ByName<VRTwistKnob, CKnob>, CKnob.Decrease);

            LightsButton("Nav Lights Toggle", "Nav Lights", ByName<VRTwistKnobInt, CKnobInt>, CKnobInt.Cycle, r: Dash);
            LightsButton("Nav Lights On", "Nav Lights", ByName<VRTwistKnobInt, CKnobInt>, CKnobInt.Set, 1, r: Dash);
            LightsButton("Nav Lights Off", "Nav Lights", ByName<VRTwistKnobInt, CKnobInt>, CKnobInt.Set, 0, r: Dash);

            LightsButton("Strobe Lights Toggle", "Strobe Lights", ByName<VRTwistKnobInt, CKnobInt>, CKnobInt.Cycle, r: Dash);
            LightsButton("Strobe Lights On", "Strobe Lights", ByName<VRTwistKnobInt, CKnobInt>, CKnobInt.Set, 1, r: Dash);
            LightsButton("Strobe Lights Off", "Strobe Lights", ByName<VRTwistKnobInt, CKnobInt>, CKnobInt.Set, 0, r: Dash);

            LightsButton("Landing Lights Toggle", "LandingLight", ByName<VRLever, CLever>, CLever.Cycle, r: Dash);
            LightsButton("Landing Lights On", "LandingLight", ByName<VRLever, CLever>, CLever.Set, 1, r: Dash);
            LightsButton("Landing Lights Off", "LandingLight", ByName<VRLever, CLever>, CLever.Set, 0, r: Dash);

            AddPostUpdateControl("Instrument Brightness");
        }

        protected override void CreateMiscControls()
        {
            MiscButton("Canopy Toggle", "Canopy", ByManifest<VRLever, CLever>, CLever.Cycle, i: 7);
            MiscButton("Canopy Open", "Canopy", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 7);
            MiscButton("Canopy Close", "Canopy", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 7);

            MiscButton("Raise Seat", "Raise Seat", ByManifest<VRButton, CButton>, CButton.Use, i: 14);
            MiscButton("Lower Seat", "Lower Seat", ByManifest<VRButton, CButton>, CButton.Use, i: 15);
            MiscButton("Eject", "Eject", ByType<EjectHandle, CEject>, CEject.Pull);

            MiscButton("Fuel Port Toggle", "Fuel Port", ByManifest<VRLever, CLever>, CLever.Cycle, i: 11);
            MiscButton("Fuel Port Open", "Fuel Port", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 11);
            MiscButton("Fuel Port Close", "Fuel Port", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 11);

            MiscButton("Fuel Dump Toggle", "Switch Cover (Fuel Dump)", ByManifest<VRLever, CLeverCovered>, CLeverCovered.Cycle, i: 13);
            MiscButton("Fuel Dump On", "Switch Cover (Fuel Dump)", ByManifest<VRLever, CLeverCovered>, CLeverCovered.Set, 1, i: 13);
            MiscButton("Fuel Dump Off", "Switch Cover (Fuel Dump)", ByManifest<VRLever, CLeverCovered>, CLeverCovered.Set, 0, i: 13);

            MiscButton("Jettison Execute", "Jettison Switch", ByName<VRTwistKnobInt, CKnobInt>, CKnobInt.Push, r: Dash);
            MiscButton("Jettison Cycle", "Jettison Switch", ByName<VRTwistKnobInt, CKnobInt>, CKnobInt.Cycle, r: Dash);
            MiscButton("Jettison Next", "Jettison Switch", ByName<VRTwistKnobInt, CKnobInt>, CKnobInt.Next, r: Dash);
            MiscButton("Jettison Prev", "Jettison Switch", ByName<VRTwistKnobInt, CKnobInt>, CKnobInt.Prev, r: Dash);
            MiscButton("Jettison Mark All", "Jettison Switch", ByName<VRTwistKnobInt, CKnobInt>, CKnobInt.Set, 0, r: Dash);
            MiscButton("Jettison Mark Ext", "Jettison Switch", ByName<VRTwistKnobInt, CKnobInt>, CKnobInt.Set, 1, r: Dash);
            MiscButton("Jettison Mark Empty", "Jettison Switch", ByName<VRTwistKnobInt, CKnobInt>, CKnobInt.Set, 2, r: Dash);
            MiscButton("Jettison Mark Sel", "Jettison Switch", ByName<VRTwistKnobInt, CKnobInt>, CKnobInt.Set, 3, r: Dash);
        }
    }
}