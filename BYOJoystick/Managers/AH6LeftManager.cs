using BYOJoystick.Controls;
using BYOJoystick.Managers.Base;
using System;
using System.Security.Policy;
using VTOLVR.DLC.Rotorcraft;
using VTOLVR.Multiplayer;
using static MFD;

namespace BYOJoystick.Managers
{
    public class AH6LeftManager : Manager
    {
        public override string GameName => "AH-6 Little Bird Left";
        public override string ShortName => "AH6Front";
        public override bool IsMulticrew => true;
        public override bool IsSeatA => false;

        private static string Dash => "PassengerOnlyObjects/DashCanvas/Rear";
        private static string UpFrontDisplay => "PassengerOnlyObjects/DashCanvas/Rear/UpfrontDisplay_rear";
        private static string Cont => "AH-6_V1/CockpitItems/MultigripCollectiveCPG";
        private static string SideJoystick => "AH-6_V1/Fuselage/Front_Interior/StickMount/CoPilotStickParent";
        private static string EjectHandle => "PassengerOnlyObjects/bailBase_Front";

        private CJoystick Joysticks(string name, string root, bool nullable, bool checkName, int idx)
        {
            return GetJoysticksByPaths(name, SideJoystick, null);
        }

        protected override void PreMapping()
        {
        }

        protected override void CreateFlightControls()
        {
            FlightAxisC("Joystick Pitch", "Joystick", Joysticks, CJoystick.SetPitch);
            FlightAxisC("Joystick Yaw", "Joystick", Joysticks, CJoystick.SetYaw);
            FlightAxisC("Joystick Roll", "Joystick", Joysticks, CJoystick.SetRoll);

            FlightAxis("Power", "Power Lever (Front)", ByManifest<VRThrottle, CThrottle>, CThrottle.Set, i: 1);
            FlightButton("Power Increase", "Power Lever (Front)", ByManifest<VRThrottle, CThrottle>, CThrottle.Decrease, i: 1);
            FlightButton("Power Decrease", "Power Lever (Front)", ByManifest<VRThrottle, CThrottle>, CThrottle.Increase, i: 1);

            FlightAxis("Collective", "Collective (Front)", ByManifest<VRThrottle, CThrottle>, CThrottle.Set, i: 0);
            FlightButton("Collective Up", "Collective (Front)", ByManifest<VRThrottle, CThrottle>, CThrottle.Increase, i: 0);
            FlightButton("Collective Down", "Collective (Front)", ByManifest<VRThrottle, CThrottle>, CThrottle.Decrease, i: 0);

            FlightButton("Trim Pitch Up", "Joystick", Joysticks, CJoystick.ThumbstickUp);
            FlightButton("Trim Pitch Down", "Joystick", Joysticks, CJoystick.ThumbstickDown);
            FlightButton("Trim Roll Left", "Joystick", Joysticks, CJoystick.ThumbstickLeft);
            FlightButton("Trim Roll Right", "Joystick", Joysticks, CJoystick.ThumbstickRight);
            FlightButton("Trim Yaw Left", "Coll Functions", ByType<AH94CollectiveFunctions, CCollFuncs>, CCollFuncs.TrimYawLeft, r: Cont);
            FlightButton("Trim Yaw Right", "Coll Functions", ByType<AH94CollectiveFunctions, CCollFuncs>, CCollFuncs.TrimYawRight, r: Cont);

            FlightButton("Rotor Brake Toggle", "Rotor Brake", ByManifest<VRLever, CLever>, CLever.Cycle, i: 0);
            FlightButton("Rotor Brake On", "Rotor Brake", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 0);
            FlightButton("Rotor Brake Off", "Rotor Brake", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 0);

            AddPostUpdateControl("Joystick");
            AddPostUpdateControl("Power Lever (Front)");
            AddPostUpdateControl("Collective (Front)");
            AddPostUpdateControl("Coll Functions");
        }

        protected override void CreateAssistControls()
        {
            AssistAxis("SAS Level", "SAS Level (Rear)", ByName<VRTwistKnob, CKnob>, CKnob.Set, r: Dash);
            AssistButton("SAS Level Increase", "SAS Level (Rear)", ByName<VRTwistKnob, CKnob>, CKnob.Increase, r: Dash);
            AssistButton("SAS Level Decrease", "SAS Level (Rear)", ByName<VRTwistKnob, CKnob>, CKnob.Decrease, r: Dash);

            AddPostUpdateControl("SAS Level (Rear)");
        }

        protected override void CreateNavigationControls()
        {
            NavButton("A/P Nav Mode", "Nav AP (Rear)", ByName<VRInteractable, CInteractable>, CInteractable.Use);
            NavButton("A/P Hvr Mode", "Hover AP (Rear)", ByName<VRInteractable, CInteractable>, CInteractable.Use);
            NavButton("A/P Hdg Hold", "Heading AP (Rear)", ByName<VRInteractable, CInteractable>, CInteractable.Use);
            NavButton("A/P Alt Hold", "Altitude AP (Rear)", ByName<VRInteractable, CInteractable>, CInteractable.Use);
            NavButton("A/P Off", "AP Off (Rear)", ByName<VRInteractable, CInteractable>, CInteractable.Use);

            NavButton("Clear Waypoint", "Clear Waypoint", ByManifest<VRButton, CButton>, CButton.Use, i: 13);
        }

        protected override void CreateSystemsControls()
        {
            SystemsButton("Clear Cautions", "Master Caution (Rear)", ByManifest<VRButton, CButton>, CButton.Use, i: 15);

            SystemsButton("Master Arm Toggle", "Master Arm (Rear)", ByManifest<VRButton, CButton>, CButton.Use, i: 76);
            SystemsButton("Master Safe Toggle", "Master Safe (Rear)", ByManifest<VRButton, CButton>, CButton.Use, i: 77);

            SystemsButton("Fire Weapon", "Cyclic (Rear)", Joysticks, CJoystick.Trigger);
            SystemsButton("Cycle Weapons", "Cyclic (Rear)", Joysticks, CJoystick.MenuButton);

            SystemsButton("Fire Countermeasures", "Coll Functions", ByType<AH94CollectiveFunctions, CCollFuncs>, CCollFuncs.FireCM, r: Cont);
            SystemsButton("Flares Toggle", "Toggle Flares (Rear)", ByManifest<VRButton, CButton>, CButton.Use, i: 79);
            SystemsButton("Chaff Toggle", "Toggle Chaff (Rear)", ByManifest<VRButton, CButton>, CButton.Use, i: 78);

            SystemsButton("Engine On", "Starter Left (Rear)", ByManifest<VRLever, CLever>, CLever.Set, 2, i: 3);
            SystemsButton("Engine Off", "Starter Left (Rear)", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 3);

            SystemsButton("Main Battery On", "Main Battery (Rear)", ByManifest<VRLever, CLever>, CLever.Set, 2, i: 1);
            SystemsButton("Main Battery Off", "Main Battery (Rear)", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 1);

            SystemsButton("APU On", "Auxilliary Power (Rear)", ByManifest<VRLever, CLever>, CLever.Set, 2, i: 2);
            SystemsButton("APU Off", "Auxilliary Power (Rear)", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 2);
        }

        protected override void CreateHUDControls()
        {
            HUDButton("Helmet NV Toggle", "Helmet", HelmetController, CHelmet.ToggleNightVision);
            HUDButton("Helmet NV On", "Helmet", HelmetController, CHelmet.EnableNightVision);
            HUDButton("Helmet NV Off", "Helmet", HelmetController, CHelmet.DisableNightVision);

            AddPostUpdateControl("HMD Brightness (Rear)");
        }

        protected override void CreateNumPadControls()
        {
            NumPadButton("1", "1", ByName<VRInteractable, CInteractable>, CInteractable.Use);
            NumPadButton("2", "2", ByName<VRInteractable, CInteractable>, CInteractable.Use);
            NumPadButton("3", "3", ByName<VRInteractable, CInteractable>, CInteractable.Use);
            NumPadButton("4", "4", ByName<VRInteractable, CInteractable>, CInteractable.Use);
            NumPadButton("5", "5", ByName<VRInteractable, CInteractable>, CInteractable.Use);
            NumPadButton("6", "6", ByName<VRInteractable, CInteractable>, CInteractable.Use);
            NumPadButton("7", "7", ByName<VRInteractable, CInteractable>, CInteractable.Use);
            NumPadButton("8", "8", ByName<VRInteractable, CInteractable>, CInteractable.Use);
            NumPadButton("9", "9", ByName<VRInteractable, CInteractable>, CInteractable.Use);
            NumPadButton("0", "0", ByName<VRInteractable, CInteractable>, CInteractable.Use);
            NumPadButton("Enter", "Enter", ByName<VRInteractable, CInteractable>, CInteractable.Use);
            NumPadButton("Clear", "Clear", ByName<VRInteractable, CInteractable>, CInteractable.Use);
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

            DisplayButton("ADI Power Toggle", "ADI Power", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Cycle, i: 1);
            DisplayButton("ADI Power On", "ADI Power", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Set, 1, i: 1);
            DisplayButton("ADI Power Off", "ADI Power", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Set, 0, i: 1);

            DisplayButton("RWR Power Toggle", "RWR Power (Rear)", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Cycle, i: 0);
            DisplayButton("RWR Power On", "RWR Power (Rear)", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Set, 1, i: 0);
            DisplayButton("RWR Power Off", "RWR Power (Rear)", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Set, 0, i: 0);

            DisplayButton("UFD Power Toggle", "UFD", UFD, CUFD.PowerToggle);
            DisplayButton("UFD Power On", "UFD", UFD, CUFD.PowerOn);
            DisplayButton("UFD Power Off", "UFD", UFD, CUFD.PowerOff);

            DisplayButton("UFD Next Page", "UFD", UFD, CUFD.Next);
            DisplayButton("UFD Prev Page", "UFD", UFD, CUFD.Previous);
            DisplayButton("UFD Fuel Page", "UFD", UFD, CUFD.Fuel);
            DisplayButton("UFD Autopilot Page", "UFD", UFD, CUFD.AP);
            DisplayButton("UFD Status Page", "UFD", UFD, CUFD.Status);
            DisplayButton("UFD Radio Page", "UFD", UFD, CUFD.Radio);

            DisplayAxis("MFD Brightness", "MFD Brightness (Rear)", ByName<VRTwistKnob, CKnob>, CKnob.Set);
            DisplayButton("MFD Brightness Increase", "MFD Brightness (Rear)", ByName<VRTwistKnob, CKnob>, CKnob.Increase);
            DisplayButton("MFD Brightness Decrease", "MFD Brightness (Rear)", ByName<VRTwistKnob, CKnob>, CKnob.Decrease);

            DisplayButton("MFD Swap", "Swap MFDs (Rear)", ByManifest<VRButton, CButton>, CButton.Use, i: 14);

            DisplayButton("MFD Left Toggle", "MFD1 Power", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Cycle, i: 6);
            DisplayButton("MFD Left On", "MFD1 Power", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Set, 1, i: 6);
            DisplayButton("MFD Left Off", "MFD1 Power", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Set, 0, i: 6);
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

            DisplayButton("MFD Right Toggle", "MFD2 Power", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Cycle, i: 7);
            DisplayButton("MFD Right On", "MFD2 Power", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Set, 1, i: 7);
            DisplayButton("MFD Right Off", "MFD2 Power", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Set, 0, i: 7);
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

            DisplayButton("MFD Center Toggle", "MFD3 Power", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Cycle, i: 8);
            DisplayButton("MFD Center On", "MFD3 Power", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Set, 1, i: 8);
            DisplayButton("MFD Center Off", "MFD3 Power", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Set, 0, i: 8);
            DisplayButton("MFD Center L1", "MFD Center", MFD, CMFD.Press, (int)MFDButtons.L1, i: 2);
            DisplayButton("MFD Center L2", "MFD Center", MFD, CMFD.Press, (int)MFDButtons.L2, i: 2);
            DisplayButton("MFD Center L3", "MFD Center", MFD, CMFD.Press, (int)MFDButtons.L3, i: 2);
            DisplayButton("MFD Center L4", "MFD Center", MFD, CMFD.Press, (int)MFDButtons.L4, i: 2);
            DisplayButton("MFD Center L5", "MFD Center", MFD, CMFD.Press, (int)MFDButtons.L5, i: 2);
            DisplayButton("MFD Center R1", "MFD Center", MFD, CMFD.Press, (int)MFDButtons.R1, i: 2);
            DisplayButton("MFD Center R2", "MFD Center", MFD, CMFD.Press, (int)MFDButtons.R2, i: 2);
            DisplayButton("MFD Center R3", "MFD Center", MFD, CMFD.Press, (int)MFDButtons.R3, i: 2);
            DisplayButton("MFD Center R4", "MFD Center", MFD, CMFD.Press, (int)MFDButtons.R4, i: 2);
            DisplayButton("MFD Center R5", "MFD Center", MFD, CMFD.Press, (int)MFDButtons.R5, i: 2);
            DisplayButton("MFD Center T1", "MFD Center", MFD, CMFD.Press, (int)MFDButtons.T1Home, i: 2);
            DisplayButton("MFD Center T2", "MFD Center", MFD, CMFD.Press, (int)MFDButtons.T2, i: 2);
            DisplayButton("MFD Center T3", "MFD Center", MFD, CMFD.Press, (int)MFDButtons.T3, i: 2);
            DisplayButton("MFD Center T4", "MFD Center", MFD, CMFD.Press, (int)MFDButtons.T4, i: 2);
            DisplayButton("MFD Center T5", "MFD Center", MFD, CMFD.Press, (int)MFDButtons.T5, i: 2);
            DisplayButton("MFD Center B1", "MFD Center", MFD, CMFD.Press, (int)MFDButtons.B1, i: 2);
            DisplayButton("MFD Center B2", "MFD Center", MFD, CMFD.Press, (int)MFDButtons.B2, i: 2);
            DisplayButton("MFD Center B3", "MFD Center", MFD, CMFD.Press, (int)MFDButtons.B3, i: 2);
            DisplayButton("MFD Center B4", "MFD Center", MFD, CMFD.Press, (int)MFDButtons.B4, i: 2);
            DisplayButton("MFD Center B5", "MFD Center", MFD, CMFD.Press, (int)MFDButtons.B5, i: 2);

            AddPostUpdateControl("MFD Brightness (Rear)");
            AddPostUpdateControl("SOI");
        }

        protected override void CreateRadioControls()
        {
            RadioButton("Radio Transmit", "Radio", ByType<CockpitTeamRadioManager, CRadio>, CRadio.Transmit, r: Dash, n: true);

            RadioButton("Radio Channel Cycle", "Radio Channel (Rear)", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Cycle, i: 3);
            RadioButton("Radio Channel Team", "Radio Channel (Rear)", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Set, 0, i: 3);
            RadioButton("Radio Channel Freq", "Radio Channel (Rear)", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Set, 1, i: 3);
            RadioButton("Radio Channel Global", "Radio Channel (Rear)", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Set, 2, i: 3);

            RadioButton("Radio Mode Cycle", "Radio Mode (Rear)", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Cycle, i: 2);
            RadioButton("Radio Mode Next", "Radio Mode (Rear)", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Next, i: 2);
            RadioButton("Radio Mode Prev", "Radio Mode (Rear)", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Prev, i: 2);
            RadioButton("Radio Mode Hot Mic", "Radio Mode (Rear)", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Set, 0, i: 2);
            RadioButton("Radio Mode PTT", "Radio Mode (Rear)", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Set, 1, i: 2);
            RadioButton("Radio Mode Off", "Radio Mode (Rear)", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Set, 2, i: 2);

            RadioAxis("Radio Volume", "Comm Radio Volume (Rear)", ByManifest<VRTwistKnob, CKnob>, CKnob.Set, i: 3);
            RadioButton("Radio Volume Increase", "Comm Radio Volume (Rear)", ByManifest<VRTwistKnob, CKnob>, CKnob.Increase, i: 3);
            RadioButton("Radio Volume Decrease", "Comm Radio Volume (Rear)", ByManifest<VRTwistKnob, CKnob>, CKnob.Decrease, i: 3);

            RadioAxis("Radio Team Volume", "Team Radio Volume (Rear)", ByManifest<VRTwistKnob, CKnob>, CKnob.Set, i: 4, n: true);
            RadioButton("Radio Team Volume Increase", "Team Radio Volume (Rear)", ByManifest<VRTwistKnob, CKnob>, CKnob.Increase, i: 4, n: true);
            RadioButton("Radio Team Volume Decrease", "Team Radio Volume (Rear)", ByManifest<VRTwistKnob, CKnob>, CKnob.Decrease, i: 4, n: true);

            RadioButton("Intercom Toggle", "Intra Comms (Rear)", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Cycle, i: 4, n: true);
            RadioButton("Intercom On", "Intra Comms (Rear)", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Set, 0, i: 4, n: true);
            RadioButton("Intercom Off", "Intra Comms (Rear)", ByManifest<VRTwistKnobInt, CKnobInt>, CKnobInt.Set, 1, i: 4, n: true);

            RadioAxis("Intercom Volume", "Intra Comm Volume (Rear)", ByManifest<VRTwistKnob, CKnob>, CKnob.Set, i: 5, n: true);
            RadioButton("Intercom Volume Increase", "Intra Comm Volume (Rear)", ByManifest<VRTwistKnob, CKnob>, CKnob.Increase, i: 5, n: true);
            RadioButton("Intercom Volume Decrease", "Intra Comm Volume (Rear)", ByManifest<VRTwistKnob, CKnob>, CKnob.Decrease, i: 5, n: true);

            AddPostUpdateControl("Comm Radio Volume (Rear)");
            AddPostUpdateControl("Team Radio Volume (Rear)");
            AddPostUpdateControl("Intra Comm Volume (Rear)");
        }

        protected override void CreateMusicControls()
        {
            MusicButton("Music Play/Pause", "Play/Pause", ByManifest<VRButton, CButton>, CButton.Use, i: 4);
            MusicButton("Music Next", "Next Song", ByManifest<VRButton, CButton>, CButton.Use, i: 3);
            MusicButton("Music Previous", "Prev Song", ByManifest<VRButton, CButton>, CButton.Use, i: 2);
            MusicAxis("Music Volume", "MP3 Radio Volume", ByManifest<VRTwistKnob, CKnob>, CKnob.Set, i: 0);
            MusicButton("Music Volume Up", "MP3 Radio Volume", ByManifest<VRTwistKnob, CKnob>, CKnob.Increase, i: 0);
            MusicButton("Music Volume Down", "MP3 Radio Volume", ByManifest<VRTwistKnob, CKnob>, CKnob.Decrease, i: 0);

            AddPostUpdateControl("MP3 Radio Volume");
        }

        protected override void CreateLightsControls()
        {
            LightsButton("Interior Lights Toggle", "Interior Lights (Rear)", ByManifest<VRLever, CLever>, CLever.Cycle, i: 4);
            LightsButton("Interior Lights On", "Interior Lights (Rear)", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 4);
            LightsButton("Interior Lights Off", "Interior Lights (Rear)", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 4);

            LightsButton("Instrument Lights Toggle", "Instrument Lights (Rear)", ByManifest<VRLever, CLever>, CLever.Cycle, i: 5);
            LightsButton("Instrument Lights On", "Instrument Lights (Rear)", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 5);
            LightsButton("Instrument Lights Off", "Instrument Lights (Rear)", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 5);
            LightsAxis("Instrument Brightness", "Instrument Brightness (Rear)", ByManifest<VRTwistKnob, CKnob>, CKnob.Set, i: 2);
            LightsButton("Instrument Brightness Increase", "Instrument Brightness (Rear)", ByManifest<VRTwistKnob, CKnob>, CKnob.Increase, i: 2);
            LightsButton("Instrument Brightness Decrease", "Instrument Brightness (Rear)", ByManifest<VRTwistKnob, CKnob>, CKnob.Decrease, i: 2);

            LightsButton("Nav Lights Toggle", "Nav Lights (Rear)", ByManifest<VRLever, CLever>, CLever.Cycle, i: 8);
            LightsButton("Nav Lights On", "Nav Lights (Rear)", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 8);
            LightsButton("Nav Lights Off", "Nav Lights (Rear)", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 8);

            LightsButton("Strobe Lights Toggle", "Strobe Lights (Rear)", ByManifest<VRLever, CLever>, CLever.Cycle, i: 7);
            LightsButton("Strobe Lights On", "Strobe Lights (Rear)", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 7);
            LightsButton("Strobe Lights Off", "Strobe Lights (Rear)", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 7);

            LightsButton("Landing Lights Toggle", "Landing Lights (Rear)", ByManifest<VRLever, CLever>, CLever.Cycle, i: 6);
            LightsButton("Landing Lights On", "Landing Lights (Rear)", ByManifest<VRLever, CLever>, CLever.Set, 1, i: 6);
            LightsButton("Landing Lights Off", "Landing Lights (Rear)", ByManifest<VRLever, CLever>, CLever.Set, 0, i: 6);

            AddPostUpdateControl("Instrument Brightness (Rear)");
        }

        protected override void CreateMiscControls()
        {
            MiscButton("Raise Seat", "Raise Seat", ByName<VRButton, CButton>, CButton.Use, r: Dash);
            MiscButton("Lower Seat", "Lower Seat", ByName<VRButton, CButton>, CButton.Use, r: Dash);
            MiscButton("Eject", "Eject", ByType<EjectHandle, CEject>, CEject.Pull, r: EjectHandle);

            MiscButton("Jettison Execute", "Jettison (Rear)", ByManifest<VRButton, CButton>, CButton.Use, i: 7);
            MiscButton("Jettison L TIP", "Mark Jett L TIP (Rear)", ByManifest<VRButton, CButton>, CButton.Use, i: 5);
            MiscButton("Jettison R TIP", "Mark Jett R TIP (Rear)", ByManifest<VRButton, CButton>, CButton.Use, i: 6);
        }

        private CUFD UFD(string name, string root, bool nullable, bool checkName, int idx)
        {
            if (TryGetExistingControl<CUFD>(name, out var existingControl))
                return existingControl;
            var switcher = GetGameObject(Dash).GetComponentInChildren<MultiObjectSwitcher>();
            if (switcher == null)
                throw new InvalidOperationException("Could not find UFD switcher");

            var powerUnit = GetGameObject(UpFrontDisplay).GetComponentInChildren<ObjectPowerUnit>();
            if (powerUnit == null)
                throw new InvalidOperationException("Could not find UFD power unit");

            var powerButton = ByManifest<VRButton, CButton>("UFD Power (Rear)", null, false, true, 11);
            if (powerButton == null)
                throw new InvalidOperationException("Could not find UFD power button");

            var fuelPageButton = ByManifest<VRButton, CButton>("UFD Fuel (Rear)", null, false, true, 8);
            if (fuelPageButton == null)
                throw new InvalidOperationException("Could not find UFD fuel page button");

            var apPageButton = ByManifest<VRButton, CButton>("UFD Autopilot (Rear)", null, false, true, 9);
            if (apPageButton == null)
                throw new InvalidOperationException("Could not find UFD autopilot page button");

            var statusPageButton = ByManifest<VRButton, CButton>("UFD Status (Rear)", null, false, true, 12);
            if (statusPageButton == null)
                throw new InvalidOperationException("Could not find UFD status page button");

            var radioPageButton = ByManifest<VRButton, CButton>("UFD Radio (Rear)", null, false, false, 10);
            if (radioPageButton == null)
                throw new InvalidOperationException("Could not find UFD radio page button");

            var cufd = new CUFD(switcher, powerUnit, powerButton, fuelPageButton, apPageButton, statusPageButton, radioPageButton);
            Controls.Add(name, cufd);
            return cufd;
        }
    }
}