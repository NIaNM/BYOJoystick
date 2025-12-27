using BYOJoystick.Controls;
using BYOJoystick.Managers.Base;
using System.Collections.Generic;
using VTOLVR.Multiplayer;
using MFDButtons = MFD.MFDButtons;

namespace BYOJoystick.Managers
{
    public class SU47MManager : Manager
    {
        public override string GameName    => "SU-47M";
        public override string ShortName   => "SU47M";
        public override bool   IsMulticrew => false;

        private static string Numpad           => "Local/Numpad";
        private static string APAltitudeHold => "Local/DashCanvas/HUDDash/AutoPilotButtons/Altitude";
        private static string SideJoystick   => "Local/SideStickObjects";
        private static string CenterJoystick => "Local/CenterStickObjects";
        private static List<string> NVColorButtons => new List<string>
        {
             "Local/helmPanel (2)/VisorButton (1)",
             "Local/helmPanel (2)/VisorButton",
             "Local/helmPanel (2)/NVGButton",
             "Local/helmPanel (2)/VisorButton (2)"
        };
        private static List<string> SelectJettisonButtons => new List<string>
        {
            "Local/selJettPanelEdge (1)/SelJet5",
            "Local/selJettPanelEdge (1)/SelJet7",
            "Local/selJettPanelEdge (1)/SelJet6",
            "Local/selJettPanelEdge (1)/SelJet1",
            "Local/selJettPanelEdge (1)/SelJet3",
            "Local/selJettPanelEdge (1)/SelJet2",
            "Local/selJettPanelEdge (1)/SelJet8",
            "Local/selJettPanelEdge (1)/SelJet10",
            "Local/selJettPanelEdge (1)/SelJet9",
        };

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

            FlightButton("Landing Gear Toggle", "Landing Gear", ByManifest<VRLever, CLever>, CLever.Cycle, i: 7);
            FlightButton("Landing Gear Up", "Landing Gear", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 7);
            FlightButton("Landing Gear Down", "Landing Gear", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 7);

            FlightButton("Brake Lock Toggle", "Brake Locks", ByManifest<VRLever, CLever>, CLever.Cycle, i: 13);
            FlightButton("Brake Lock On", "Brake Locks", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 13);
            FlightButton("Brake Lock Off", "Brake Locks", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 13);

            FlightButton("Wing Fold Toggle", "Wing Fold", ByManifest<VRLever, CLever>, CLever.Cycle, i: 11);
            FlightButton("Wing Fold Up", "Wing Fold", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 11);
            FlightButton("Wing Fold Down", "Wing Fold", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 11);

            FlightButton("Launch Bar Toggle", "Launch Bar", ByManifest<VRLever, CLever>, CLever.Cycle, i: 12);
            FlightButton("Launch Bar Extend", "Launch Bar", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 12);
            FlightButton("Launch Bar Retract", "Launch Bar", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 12);

            FlightButton("Arrestor Hook Toggle", "Arrestor Hook", ByManifest<VRLever, CLever>, CLever.Cycle, i: 9);
            FlightButton("Arrestor Hook Extend", "Arrestor Hook", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 9);
            FlightButton("Arrestor Hook Retract", "Arrestor Hook", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 9);

            FlightButton("Catapult T/O Trim Toggle", "Cato Trim", ByName<VRLever, CLever>, CLever.Cycle);
            FlightButton("Catapult T/O Trim On", "Cato Trim", ByName<VRLever, CLever>, CLever.Set, 1);
            FlightButton("Catapult T/O Trim Off", "Cato Trim", ByName<VRLever, CLever>, CLever.Set, 0);

            FlightButton("Thrust Vectoring", "Thrust Vectoring", ByName<VRButton, CButton>, CButton.Use);

            AddPostUpdateControl("Joystick");
            AddPostUpdateControl("Throttle");
        }

        protected override void CreateAssistControls()
        {
            AssistButton("Master Toggle", "Toggle Flight Assist", ByManifest<VRLever, CLever>, CLever.Cycle, i: 16);
            AssistButton("Master On", "Toggle Flight Assist", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 16);
            AssistButton("Master Off", "Toggle Flight Assist", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 16);

            AssistButton("SAS Roll Toggle", "Toggle Roll Assist", ByManifest<VRLever, CLever>, CLever.Cycle, i: 19);
            AssistButton("SAS Roll On", "Toggle Roll Assist", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 19);
            AssistButton("SAS Roll Off", "Toggle Roll Assist", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 19);

            AssistButton("SAS Yaw Toggle", "Toggle Yaw Assist", ByManifest<VRLever, CLever>, CLever.Cycle, i: 18);
            AssistButton("SAS Yaw On", "Toggle Yaw Assist", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 18);
            AssistButton("SAS Yaw Off", "Toggle Yaw Assist", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 18);

            AssistButton("SAS Pitch Toggle", "Toggle Pitch Assist", ByManifest<VRLever, CLever>, CLever.Cycle, i: 17);
            AssistButton("SAS Pitch On", "Toggle Pitch Assist", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 17);
            AssistButton("SAS Pitch Off", "Toggle Pitch Assist", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 17);

            AssistButton("G-Limiter Toggle", "Toggle G-Limiter", ByManifest<VRLever, CLever>, CLever.Cycle, i: 21);
            AssistButton("G-Limiter On", "Toggle G-Limiter", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 21);
            AssistButton("G-Limiter Off", "Toggle G-Limiter", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 21);
        }

        protected override void CreateNavigationControls()
        {
            NavButton("A/P Nav Mode", "Navigation Mode", ByManifest<VRButton, CButton>, CButton.Use, i: 6);
            NavButton("A/P Spd Hold", "Airspeed Hold", ByManifest<VRButton, CButton>, CButton.Use, i: 4);
            NavButton("A/P Hdg Hold", "Heading Hold", ByManifest<VRButton, CButton>, CButton.Use, i: 3);
            NavButton("A/P Alt Hold", "Altitude Hold", ByType<VRButton, CButton>, CButton.Use, r: APAltitudeHold, c: false);
            NavButton("A/P Off", "All AP Off", ByManifest<VRButton, CButton>, CButton.Use, i: 5);

            NavButton("Altitude Mode Toggle", "Toggle Altitude Mode", ByManifest<VRButton, CButton>, CButton.Use, i: 1);
            NavButton("Clear Waypoint", "Clear Waypoint", ByManifest<VRButton, CButton>, CButton.Use, i: 2);
        }

        protected override void CreateSystemsControls()
        {
            SystemsButton("Clear Cautions", "Clear Cautions", ByManifest<VRButton, CButton>, CButton.Use, i: 0);

            SystemsButton("Master Arm Toggle", "Master Arm Switch", ByManifest<VRLever, CLever>, CLever.Cycle, i: 10);
            SystemsButton("Master Arm On", "Master Arm Switch", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 10);
            SystemsButton("Master Arm Off", "Master Arm Switch", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 10);

            SystemsButton("Fire Weapon", "Joystick", Joysticks, CJoystick.Trigger, i: 0);
            SystemsButton("Cycle Weapons", "Joystick", Joysticks, CJoystick.MenuButton, i: 0);
            SystemsButton("Fire Countermeasures", "Throttle", ByManifest<VRThrottle, CThrottle>, CThrottle.MenuButton);

            SystemsButton("Flares Toggle", "Toggle Flares", ByManifest<VRLever, CLever>, CLever.Cycle, i: 15);
            SystemsButton("Flares On", "Toggle Flares", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 15);
            SystemsButton("Flares Off", "Toggle Flares", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 15);

            SystemsButton("Chaff Toggle", "Toggle Chaff", ByManifest<VRLever, CLever>, CLever.Cycle, i: 14);
            SystemsButton("Chaff On", "Toggle Chaff", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 14);
            SystemsButton("Chaff Off", "Toggle Chaff", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 14);

            SystemsButton("Engine Left Toggle", "Left Engine", ByManifest<VRLever, CLever>, CLever.Cycle, i: 2);
            SystemsButton("Engine Left On", "Left Engine", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 2);
            SystemsButton("Engine Left Off", "Left Engine", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 2);
            SystemsButton("Engine Right Toggle", "Right Engine", ByManifest<VRLever, CLever>, CLever.Cycle, i: 3);
            SystemsButton("Engine Right On", "Right Engine", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 3);
            SystemsButton("Engine Right Off", "Right Engine", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 3);

            SystemsButton("Main Battery Toggle", "Main Battery", ByManifest<VRLever, CLever>, CLever.Cycle, i: 5);
            SystemsButton("Main Battery On", "Main Battery", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 5);
            SystemsButton("Main Battery Off", "Main Battery", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 5);

            SystemsButton("APU Toggle", "Auxilliary Power", ByManifest<VRLever, CLever>, CLever.Cycle, i: 4);
            SystemsButton("APU On", "Auxilliary Power", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 4);
            SystemsButton("APU Off", "Auxilliary Power", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 4);

            SystemsButton("Radar Power Toggle", "Radar Power", ByName<VRLever, CLever>, CLever.Cycle);
            SystemsButton("Radar Power On", "Radar Power", ByName<VRLever, CLever>, CLever.Set, 0);
            SystemsButton("Radar Power Off", "Radar Power", ByName<VRLever, CLever>, CLever.Set, 1);

            SystemsButton("RWR Mode Cycle", "RWR Toggle", ByName<VRLever, CLever>, CLever.Cycle);
            SystemsButton("RWR Mode On", "RWR Toggle", ByName<VRLever, CLever>, CLever.Set, 0);
            SystemsButton("RWR Mode Off", "RWR Toggle", ByName<VRLever, CLever>, CLever.Set, 1);

            SystemsAxis("RWR Volume", "RWR Volume", ByName<VRTwistKnob, CKnob>, CKnob.Set);
            SystemsButton("RWR Volume Increase", "RWR Volume", ByName<VRTwistKnob, CKnob>, CKnob.Increase);
            SystemsButton("RWR Volume Decrease", "RWR Volume", ByName<VRTwistKnob, CKnob>, CKnob.Decrease);

            AddPostUpdateControl("RWR Volume");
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

            HUDButton("HUD Declutter Cycle", "HUD Declutter", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Cycle, i: 0);
            HUDButton("HUD Declutter Increase", "HUD Declutter", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Next, i: 0);
            HUDButton("HUD Declutter Decrease", "HUD Declutter", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Prev, i: 0);
            HUDButton("HUD Declutter 1", "HUD Declutter", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Set, 0, i: 0);
            HUDButton("HUD Declutter 2", "HUD Declutter", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Set, 1, i: 0);
            HUDButton("HUD Declutter 3", "HUD Declutter", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Set, 2, i: 0);

            HUDButton("Night HUD Toggle", "Night HUD", ByName<VRLever, CLever>, CLever.Cycle);
            HUDButton("Night HUD On", "Night HUD", ByName<VRLever, CLever>, CLever.Set, 1);
            HUDButton("Night HUD Off", "Night HUD", ByName<VRLever, CLever>, CLever.Set, 0);

            HUDButton("Helmet NV Green", "Helmet NV Green", ByType<VRButton, CButton>, CButton.Use, r: NVColorButtons[0], c: false);
            HUDButton("Helmet NV Phosphorous", "Helmet NV Phosphorous", ByType<VRButton, CButton>, CButton.Use, r: NVColorButtons[1], c: false);
            HUDButton("Helmet NV Black and White", "Helmet NV BW", ByType<VRButton, CButton>, CButton.Use, r: NVColorButtons[2], c: false);
            HUDButton("Helmet NV Amber", "Helmet NV Amber", ByType<VRButton, CButton>, CButton.Use, r: NVColorButtons[3], c: false);

            AddPostUpdateControl("HUD Tint");
        }

        protected override void CreateNumPadControls()
        {
            NumPadButton("1", "1 / Swap Radio Frequency", ByName<VRButton, CButton>, CButton.Use, r: Numpad);
            NumPadButton("2", "2 / Set Standby Frequency", ByName<VRButton, CButton>, CButton.Use, r: Numpad);
            NumPadButton("3", "3 / Set ILS Frequency", ByName<VRButton, CButton>, CButton.Use, r: Numpad);
            NumPadButton("4", "4 / Set AP Altitude", ByName<VRButton, CButton>, CButton.Use, r: Numpad);
            NumPadButton("5", "5 / Set AP Heading", ByName<VRButton, CButton>, CButton.Use, r: Numpad);
            NumPadButton("6", "6 / Set AP Speed", ByName<VRButton, CButton>, CButton.Use, r: Numpad);
            NumPadButton("7", "7 / Swap MFDs", ByName<VRButton, CButton>, CButton.Use, r: Numpad);
            NumPadButton("8", "8 / Set TGP Laser Code", ByName<VRButton, CButton>, CButton.Use, r: Numpad);
            NumPadButton("9", "9 / Set Seeker Code", ByName<VRButton, CButton>, CButton.Use, r: Numpad);
            NumPadButton("0", "0", ByName<VRButton, CButton>, CButton.Use, r: Numpad);
            NumPadButton("Enter", "Enter", ByName<VRButton, CButton>, CButton.Use, r: Numpad);
            NumPadButton("Clear", "Clear", ByName<VRButton, CButton>, CButton.Use, r: Numpad);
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

            DisplayButton("MMFD Right Toggle", "Power (MMFD Right)", ByManifest<VRButton, CButton>, CButton.Use, i: 14);
            DisplayButton("MMFD Right Info Page", "Info", ByManifest<VRButton, CButton>, CButton.Use, i: 16);
            DisplayButton("MMFD Right Fuel Page", "Fuel", ByManifest<VRButton, CButton>, CButton.Use, i: 15);

            DisplayAxis("MFD Brightness", "MFD Brightness", ByManifest<VRTwistKnob, CKnob>, CKnob.Set, i: 1);
            DisplayButton("MFD Brightness Increase", "MFD Brightness", ByManifest<VRTwistKnob, CKnob>, CKnob.Increase, i: 1);
            DisplayButton("MFD Brightness Decrease", "MFD Brightness", ByManifest<VRTwistKnob, CKnob>, CKnob.Decrease, i: 1);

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

            DisplayButton("MFD Right Toggle", "MFD Right", MFD, CMFD.PowerToggle, i: 2);
            DisplayButton("MFD Right On", "MFD Right", MFD, CMFD.PowerOn, i: 2);
            DisplayButton("MFD Right Off", "MFD Right", MFD, CMFD.PowerOff, i: 2);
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

            DisplayButton("MFD Center Toggle", "MFD Center", MFD, CMFD.PowerToggle, i: 1);
            DisplayButton("MFD Center On", "MFD Center", MFD, CMFD.PowerOn, i: 1);
            DisplayButton("MFD Center Off", "MFD Center", MFD, CMFD.PowerOff, i: 1);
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

            RadioButton("Radio Channel Cycle", "Radio Channel", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Cycle, i: 3);
            RadioButton("Radio Channel Team", "Radio Channel", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Set, 0, i: 3);
            RadioButton("Radio Channel Freq", "Radio Channel", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Set, 1, i: 3);
            RadioButton("Radio Channel Global", "Radio Channel", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Set, 2, i: 3);

            RadioButton("Radio Mode Cycle", "Radio Mode", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Cycle, i: 2);
            RadioButton("Radio Mode Next", "Radio Mode", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Next, i: 2);
            RadioButton("Radio Mode Prev", "Radio Mode", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Prev, i: 2);
            RadioButton("Radio Mode Hot Mic", "Radio Mode", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Set, 0, i: 2);
            RadioButton("Radio Mode PTT", "Radio Mode", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Set, 1, i: 2);
            RadioButton("Radio Mode Off", "Radio Mode", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Set, 2, i: 2);

            RadioAxis("Radio Volume", "Comm Radio Volume", ByManifest<VRTwistKnob, CKnob>, CKnob.Set, i: 5);
            RadioButton("Radio Volume Increase", "Comm Radio Volume", ByManifest<VRTwistKnob, CKnob>, CKnob.Increase, i: 5);
            RadioButton("Radio Volume Decrease", "Comm Radio Volume", ByManifest<VRTwistKnob, CKnob>, CKnob.Decrease, i: 5);

            RadioAxis("Radio Team Volume", "Team Radio Volume", ByName<VRTwistKnob, CKnob>, CKnob.Set, n: true);
            RadioButton("Radio Team Volume Increase", "Team Radio Volume", ByName<VRTwistKnob, CKnob>, CKnob.Increase, n: true);
            RadioButton("Radio Team Volume Decrease", "Team Radio Volume", ByName<VRTwistKnob, CKnob>, CKnob.Decrease, n: true);

            AddPostUpdateControl("Comm Radio Volume");
            AddPostUpdateControl("Team Radio Volume");
        }

        protected override void CreateMusicControls()
        {
            MusicButton("Music Play/Pause", "Play/Pause", ByManifest<VRButton, CButton>, CButton.Use, i: 52);
            MusicButton("Music Next", "Next Song", ByManifest<VRButton, CButton>, CButton.Use, i: 51);
            MusicButton("Music Previous", "Prev Song", ByManifest<VRButton, CButton>, CButton.Use, i: 50);
            MusicAxis("Music Volume", "Radio Volume", ByManifest<VRTwistKnob, CKnob>, CKnob.Set, i: 6);
            MusicButton("Music Volume Up", "Radio Volume", ByManifest<VRTwistKnob, CKnob>, CKnob.Increase, i: 6);
            MusicButton("Music Volume Down", "Radio Volume", ByManifest<VRTwistKnob, CKnob>, CKnob.Decrease, i: 6);

            AddPostUpdateControl("Radio Volume");
        }

        protected override void CreateLightsControls()
        {
            LightsButton("Interior Lights Toggle", "Interior Lights", ByManifest<VRLever, CLever>, CLever.Cycle, i: 24);
            LightsButton("Interior Lights On", "Interior Lights", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 24);
            LightsButton("Interior Lights Off", "Interior Lights", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 24);

            LightsButton("Instrument Lights Toggle", "Instrument Lights", ByManifest<VRLever, CLever>, CLever.Cycle, i: 25);
            LightsButton("Instrument Lights On", "Instrument Lights", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 25);
            LightsButton("Instrument Lights Off", "Instrument Lights", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 25);

            LightsButton("Nav Lights Toggle", "Nav Lights", ByManifest<VRLever, CLever>, CLever.Cycle, i: 28);
            LightsButton("Nav Lights On", "Nav Lights", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 28);
            LightsButton("Nav Lights Off", "Nav Lights", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 28);

            LightsButton("Formation Lights Toggle", "Formation Lights", ByName<VRLever, CLever>, CLever.Cycle);
            LightsButton("Formation Lights On", "Formation Lights", ByName<VRLever, CLever>, CLever.Set, 1);
            LightsButton("Formation Lights Off", "Formation Lights", ByName<VRLever, CLever>, CLever.Set, 0);

            LightsButton("Strobe Lights Toggle", "Strobe Lights", ByManifest<VRLever, CLever>, CLever.Cycle, i: 27);
            LightsButton("Strobe Lights On", "Strobe Lights", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 27);
            LightsButton("Strobe Lights Off", "Strobe Lights", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 27);

            LightsButton("Landing Lights Toggle", "Landing Lights", ByManifest<VRLever, CLever>, CLever.Cycle, i: 26);
            LightsButton("Landing Lights On", "Landing Lights", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 26);
            LightsButton("Landing Lights Off", "Landing Lights", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 26);

            AddPostUpdateControl("Instrument Brightness");
        }

        protected override void CreateMiscControls()
        {
            MiscButton("Canopy Toggle", "Canopy", ByManifest<VRLever, CLever>, CLever.Cycle, i: 6);
            MiscButton("Canopy Open", "Canopy", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 6);
            MiscButton("Canopy Close", "Canopy", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 6);

            MiscButton("Raise Seat", "Raise Seat", ByManifest<VRButton, CButton>, CButton.Use, i: 12);
            MiscButton("Lower Seat", "Lower Seat", ByManifest<VRButton, CButton>, CButton.Use, i: 13);
            MiscButton("Eject", "Eject", ByType<EjectHandle, CEject>, CEject.Pull);

            MiscButton("Fuel Port Toggle", "Fuel Port", ByManifest<VRLever, CLever>, CLever.Cycle, i: 22);
            MiscButton("Fuel Port Open", "Fuel Port", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 22);
            MiscButton("Fuel Port Close", "Fuel Port", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 22);

            MiscButton("Fuel Dump Toggle", "Fuel Dump Switch", ByManifest<VRLever, CLever>, CLever.Cycle, i: 23);
            MiscButton("Fuel Dump On", "Fuel Dump Switch", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 23);
            MiscButton("Fuel Dump Off", "Fuel Dump Switch", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 23);

            MiscButton("Jettison Execute", "Jettison", ByManifest<VRButton, CButton>, CButton.Use, i: 7);
            MiscButton("Jettison Mark All", "Jettison All", ByManifest<VRButton, CButton>, CButton.Use, i: 8);
            MiscButton("Jettison Mark Empty", "Jettison Empty", ByManifest<VRButton, CButton>, CButton.Use, i: 9);
            MiscButton("Jettison Mark Ext. Tanks", "Jettison Ext Hardpoints", ByManifest<VRButton, CButton>, CButton.Use, i: 11);
            MiscButton("Jettison Clear Marks", "Clear Jettison Marks", ByManifest<VRButton, CButton>, CButton.Use, i: 10);

            MiscButton("Jettison Select LL", "Jettison Select LL", ByType<VRButton, CButton>, CButton.Use, r: SelectJettisonButtons[0], c: false);
            MiscButton("Jettison Select LC", "Jettison Select LC", ByType<VRButton, CButton>, CButton.Use, r: SelectJettisonButtons[1], c: false);
            MiscButton("Jettison Select LR", "Jettison Select LR", ByType<VRButton, CButton>, CButton.Use, r: SelectJettisonButtons[2], c: false);
            MiscButton("Jettison Select IL", "Jettison Select IL", ByType<VRButton, CButton>, CButton.Use, r: SelectJettisonButtons[3], c: false);
            MiscButton("Jettison Select IM", "Jettison Select IM", ByType<VRButton, CButton>, CButton.Use, r: SelectJettisonButtons[4], c: false);
            MiscButton("Jettison Select IR", "Jettison Select IR", ByType<VRButton, CButton>, CButton.Use, r: SelectJettisonButtons[5], c: false);
            MiscButton("Jettison Select RL", "Jettison Select RL", ByType<VRButton, CButton>, CButton.Use, r: SelectJettisonButtons[6], c: false);
            MiscButton("Jettison Select RC", "Jettison Select RC", ByType<VRButton, CButton>, CButton.Use, r: SelectJettisonButtons[7], c: false);
            MiscButton("Jettison Select RR", "Jettison Select RR", ByType<VRButton, CButton>, CButton.Use, r: SelectJettisonButtons[8], c: false);
        }
    }
}