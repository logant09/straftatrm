using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;

// Token: 0x0200001C RID: 28
public class PlayerControls : IInputActionCollection2, IInputActionCollection, IEnumerable<InputAction>, IEnumerable, IDisposable
{
	// Token: 0x1700000B RID: 11
	// (get) Token: 0x060000B6 RID: 182 RVA: 0x00005742 File Offset: 0x00003942
	public InputActionAsset asset { get; }

	// Token: 0x060000B7 RID: 183 RVA: 0x0000574C File Offset: 0x0000394C
	public PlayerControls()
	{
		this.asset = InputActionAsset.FromJson("{\n    \"name\": \"PlayerControls\",\n    \"maps\": [\n        {\n            \"name\": \"Player\",\n            \"id\": \"179457bb-2cfb-4c0d-ad53-96fd7ab76ac4\",\n            \"actions\": [\n                {\n                    \"name\": \"Move\",\n                    \"type\": \"Value\",\n                    \"id\": \"321658bb-4ef2-4b28-937f-297e62ca5ce6\",\n                    \"expectedControlType\": \"Vector2\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": true\n                },\n                {\n                    \"name\": \"LeftClick\",\n                    \"type\": \"Button\",\n                    \"id\": \"a7b4cf33-a673-4de2-af0d-6b4794c2bb84\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"RightClick\",\n                    \"type\": \"Button\",\n                    \"id\": \"4df23e9c-6428-481f-a5eb-9aad8f0ff574\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"FireHold\",\n                    \"type\": \"Value\",\n                    \"id\": \"ef0f886b-d683-4a59-8c59-09cb3caf078a\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": true\n                },\n                {\n                    \"name\": \"Jump\",\n                    \"type\": \"Button\",\n                    \"id\": \"4e601573-0ec5-4a6a-8902-cfadbc65564a\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"MoveUp\",\n                    \"type\": \"Value\",\n                    \"id\": \"911cafa0-00bf-422f-9aed-cfd4ad527817\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": true\n                },\n                {\n                    \"name\": \"Run\",\n                    \"type\": \"Value\",\n                    \"id\": \"7936f870-e440-4af5-a61a-705629facdc8\",\n                    \"expectedControlType\": \"Axis\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": true\n                },\n                {\n                    \"name\": \"MouseX\",\n                    \"type\": \"PassThrough\",\n                    \"id\": \"dad6e2a6-0656-4eb1-8f66-e00c58311fe0\",\n                    \"expectedControlType\": \"Axis\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"MouseY\",\n                    \"type\": \"PassThrough\",\n                    \"id\": \"2a419f02-204c-4d5b-9a8b-d78d0194db58\",\n                    \"expectedControlType\": \"Axis\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"Zoom\",\n                    \"type\": \"Button\",\n                    \"id\": \"29119d52-76a8-4bd5-ab1b-36c3693beb52\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"Crouch\",\n                    \"type\": \"Button\",\n                    \"id\": \"a4f9be33-43a5-488d-afa2-4e59a02ecefb\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"Interact\",\n                    \"type\": \"Button\",\n                    \"id\": \"e8f328c7-57b0-4806-9b14-3164e2be6f63\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"Drop\",\n                    \"type\": \"Button\",\n                    \"id\": \"a5b57028-9d2e-4517-a881-474507172d9b\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"Reload\",\n                    \"type\": \"Button\",\n                    \"id\": \"258d79dc-8ff1-4efb-95f7-84352b10815e\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"LeanRight\",\n                    \"type\": \"Value\",\n                    \"id\": \"bdd22510-c0c4-4e88-9328-8140796b1048\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": true\n                },\n                {\n                    \"name\": \"LeanLeft\",\n                    \"type\": \"Value\",\n                    \"id\": \"93c45d32-047e-4811-a5c6-09b9f540acf2\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": true\n                },\n                {\n                    \"name\": \"ChangeWeapon\",\n                    \"type\": \"Value\",\n                    \"id\": \"a3f79029-802d-437c-b3c0-3b90fc8ffe35\",\n                    \"expectedControlType\": \"Vector2\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": true\n                },\n                {\n                    \"name\": \"VoiceChat\",\n                    \"type\": \"Value\",\n                    \"id\": \"7b4185a2-c332-4cea-9334-3753c911dc1b\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": true\n                },\n                {\n                    \"name\": \"Any\",\n                    \"type\": \"Button\",\n                    \"id\": \"75122081-0404-4998-a12d-6d9526f595da\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"AnyGamepad\",\n                    \"type\": \"Button\",\n                    \"id\": \"3c2c13ae-2010-4990-a4ec-6f2a497e2a78\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                }\n            ],\n            \"bindings\": [\n                {\n                    \"name\": \"WASD\",\n                    \"id\": \"00ca640b-d935-4593-8157-c05846ea39b3\",\n                    \"path\": \"Dpad\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"Move\",\n                    \"isComposite\": true,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"up\",\n                    \"id\": \"e2062cb9-1b15-46a2-838c-2f8d72a0bdd9\",\n                    \"path\": \"<Keyboard>/w\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \";Keyboard&Mouse\",\n                    \"action\": \"Move\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"down\",\n                    \"id\": \"320bffee-a40b-4347-ac70-c210eb8bc73a\",\n                    \"path\": \"<Keyboard>/s\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \";Keyboard&Mouse\",\n                    \"action\": \"Move\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"left\",\n                    \"id\": \"d2581a9b-1d11-4566-b27d-b92aff5fabbc\",\n                    \"path\": \"<Keyboard>/a\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \";Keyboard&Mouse\",\n                    \"action\": \"Move\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"right\",\n                    \"id\": \"fcfe95b8-67b9-4526-84b5-5d0bc98d6400\",\n                    \"path\": \"<Keyboard>/d\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \";Keyboard&Mouse\",\n                    \"action\": \"Move\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"Gamepad\",\n                    \"id\": \"88951db5-fd39-4195-a698-97decb79f444\",\n                    \"path\": \"Dpad\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"Move\",\n                    \"isComposite\": true,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"up\",\n                    \"id\": \"dbe829e2-959c-4a84-8324-83b4987605a2\",\n                    \"path\": \"<Gamepad>/leftStick/up\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Gamepad\",\n                    \"action\": \"Move\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"down\",\n                    \"id\": \"45995e3a-7ed1-4bd2-bd39-cb6c5974206a\",\n                    \"path\": \"<Gamepad>/leftStick/down\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Gamepad\",\n                    \"action\": \"Move\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"left\",\n                    \"id\": \"4165b590-fbfc-4c04-93ab-3e4f2ae9e3a5\",\n                    \"path\": \"<Gamepad>/leftStick/left\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Gamepad\",\n                    \"action\": \"Move\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"right\",\n                    \"id\": \"59237484-f267-44ed-854b-a57b8020a1fa\",\n                    \"path\": \"<Gamepad>/leftStick/right\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Gamepad\",\n                    \"action\": \"Move\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"143bb1cd-cc10-4eca-a2f0-a3664166fe91\",\n                    \"path\": \"<Gamepad>/rightTrigger\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"LeftClick\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"05f6913d-c316-48b2-a6bb-e225f14c7960\",\n                    \"path\": \"<Mouse>/leftButton\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \";Keyboard&Mouse\",\n                    \"action\": \"LeftClick\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"886e731e-7071-4ae4-95c0-e61739dad6fd\",\n                    \"path\": \"<Touchscreen>/primaryTouch/tap\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \";Touch\",\n                    \"action\": \"LeftClick\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"ee3d0cd2-254e-47a7-a8cb-bc94d9658c54\",\n                    \"path\": \"<Joystick>/trigger\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Joystick\",\n                    \"action\": \"LeftClick\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"8255d333-5683-4943-a58a-ccb207ff1dce\",\n                    \"path\": \"<XRController>/{PrimaryAction}\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"XR\",\n                    \"action\": \"LeftClick\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"46d08182-1407-47ba-9c81-fbeec310fad3\",\n                    \"path\": \"<Keyboard>/space\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard&Mouse\",\n                    \"action\": \"Jump\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"ebb90c5a-c512-4c14-a0c6-eaee792a038b\",\n                    \"path\": \"<Gamepad>/buttonSouth\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Gamepad\",\n                    \"action\": \"Jump\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"1f3c511f-eed1-4c38-84cf-7d4068f71bb8\",\n                    \"path\": \"<Keyboard>/leftShift\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"Run\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"380f2a77-bf6b-4dba-918b-a37714d94ef0\",\n                    \"path\": \"<Gamepad>/leftStickPress\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Gamepad\",\n                    \"action\": \"Run\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"1435765a-fd5e-4407-9a21-2724fd0912b0\",\n                    \"path\": \"<Mouse>/delta/x\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"MouseX\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"907c24a1-b7e7-4398-995b-23dcb9cccc02\",\n                    \"path\": \"<Gamepad>/rightStick/x\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Gamepad\",\n                    \"action\": \"MouseX\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"0acebc2d-53bb-46a1-9125-17b9d1163cb1\",\n                    \"path\": \"<Mouse>/delta/y\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"MouseY\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"1761be3e-1659-4499-8874-c3b042c72e55\",\n                    \"path\": \"<XInputController>/rightStick/y\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Gamepad\",\n                    \"action\": \"MouseY\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"9e1ed1ad-a6af-4d47-b4cb-d69c1997010a\",\n                    \"path\": \"<Mouse>/rightButton\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"Zoom\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"09ce4312-885d-4ca8-b3e3-b0ef27d85473\",\n                    \"path\": \"<Gamepad>/leftTrigger\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Gamepad\",\n                    \"action\": \"Zoom\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"ed418e85-49bb-4fd1-ba32-9f82c2f0d663\",\n                    \"path\": \"<Keyboard>/ctrl\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"Crouch\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"cfa380b5-2bf5-45c3-a37b-1f50b8ad9306\",\n                    \"path\": \"<Gamepad>/buttonEast\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Gamepad\",\n                    \"action\": \"Crouch\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"3a978059-e218-49d7-8b2a-7747ac611899\",\n                    \"path\": \"<Mouse>/rightButton\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Keyboard&Mouse\",\n                    \"action\": \"RightClick\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"3c42f574-adf2-41a3-be4b-b5b343db60e2\",\n                    \"path\": \"<Touchscreen>/primaryTouch/tap\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Touch\",\n                    \"action\": \"RightClick\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name[...string is too long...]");
		this.m_Player = this.asset.FindActionMap("Player", true);
		this.m_Player_Move = this.m_Player.FindAction("Move", true);
		this.m_Player_LeftClick = this.m_Player.FindAction("LeftClick", true);
		this.m_Player_RightClick = this.m_Player.FindAction("RightClick", true);
		this.m_Player_FireHold = this.m_Player.FindAction("FireHold", true);
		this.m_Player_Jump = this.m_Player.FindAction("Jump", true);
		this.m_Player_MoveUp = this.m_Player.FindAction("MoveUp", true);
		this.m_Player_Run = this.m_Player.FindAction("Run", true);
		this.m_Player_MouseX = this.m_Player.FindAction("MouseX", true);
		this.m_Player_MouseY = this.m_Player.FindAction("MouseY", true);
		this.m_Player_Zoom = this.m_Player.FindAction("Zoom", true);
		this.m_Player_Crouch = this.m_Player.FindAction("Crouch", true);
		this.m_Player_Interact = this.m_Player.FindAction("Interact", true);
		this.m_Player_Drop = this.m_Player.FindAction("Drop", true);
		this.m_Player_Reload = this.m_Player.FindAction("Reload", true);
		this.m_Player_LeanRight = this.m_Player.FindAction("LeanRight", true);
		this.m_Player_LeanLeft = this.m_Player.FindAction("LeanLeft", true);
		this.m_Player_ChangeWeapon = this.m_Player.FindAction("ChangeWeapon", true);
		this.m_Player_VoiceChat = this.m_Player.FindAction("VoiceChat", true);
		this.m_Player_Any = this.m_Player.FindAction("Any", true);
		this.m_Player_AnyGamepad = this.m_Player.FindAction("AnyGamepad", true);
		this.m_UI = this.asset.FindActionMap("UI", true);
		this.m_UI_Navigate = this.m_UI.FindAction("Navigate", true);
		this.m_UI_Submit = this.m_UI.FindAction("Submit", true);
		this.m_UI_Cancel = this.m_UI.FindAction("Cancel", true);
		this.m_UI_Point = this.m_UI.FindAction("Point", true);
		this.m_UI_Click = this.m_UI.FindAction("Click", true);
		this.m_UI_ScrollWheel = this.m_UI.FindAction("ScrollWheel", true);
		this.m_UI_MiddleClick = this.m_UI.FindAction("MiddleClick", true);
		this.m_UI_RightClick = this.m_UI.FindAction("RightClick", true);
		this.m_UI_TrackedDevicePosition = this.m_UI.FindAction("TrackedDevicePosition", true);
		this.m_UI_TrackedDeviceOrientation = this.m_UI.FindAction("TrackedDeviceOrientation", true);
	}

	// Token: 0x060000B8 RID: 184 RVA: 0x00005A88 File Offset: 0x00003C88
	public void Dispose()
	{
		UnityEngine.Object.Destroy(this.asset);
	}

	// Token: 0x1700000C RID: 12
	// (get) Token: 0x060000B9 RID: 185 RVA: 0x00005A95 File Offset: 0x00003C95
	// (set) Token: 0x060000BA RID: 186 RVA: 0x00005AA2 File Offset: 0x00003CA2
	public InputBinding? bindingMask
	{
		get
		{
			return this.asset.bindingMask;
		}
		set
		{
			this.asset.bindingMask = value;
		}
	}

	// Token: 0x1700000D RID: 13
	// (get) Token: 0x060000BB RID: 187 RVA: 0x00005AB0 File Offset: 0x00003CB0
	// (set) Token: 0x060000BC RID: 188 RVA: 0x00005ABD File Offset: 0x00003CBD
	public ReadOnlyArray<InputDevice>? devices
	{
		get
		{
			return this.asset.devices;
		}
		set
		{
			this.asset.devices = value;
		}
	}

	// Token: 0x1700000E RID: 14
	// (get) Token: 0x060000BD RID: 189 RVA: 0x00005ACB File Offset: 0x00003CCB
	public ReadOnlyArray<InputControlScheme> controlSchemes
	{
		get
		{
			return this.asset.controlSchemes;
		}
	}

	// Token: 0x060000BE RID: 190 RVA: 0x00005AD8 File Offset: 0x00003CD8
	public bool Contains(InputAction action)
	{
		return this.asset.Contains(action);
	}

	// Token: 0x060000BF RID: 191 RVA: 0x00005AE6 File Offset: 0x00003CE6
	public IEnumerator<InputAction> GetEnumerator()
	{
		return this.asset.GetEnumerator();
	}

	// Token: 0x060000C0 RID: 192 RVA: 0x00005AF3 File Offset: 0x00003CF3
	IEnumerator IEnumerable.GetEnumerator()
	{
		return this.GetEnumerator();
	}

	// Token: 0x060000C1 RID: 193 RVA: 0x00005AFB File Offset: 0x00003CFB
	public void Enable()
	{
		this.asset.Enable();
	}

	// Token: 0x060000C2 RID: 194 RVA: 0x00005B08 File Offset: 0x00003D08
	public void Disable()
	{
		this.asset.Disable();
	}

	// Token: 0x1700000F RID: 15
	// (get) Token: 0x060000C3 RID: 195 RVA: 0x00005B15 File Offset: 0x00003D15
	public IEnumerable<InputBinding> bindings
	{
		get
		{
			return this.asset.bindings;
		}
	}

	// Token: 0x060000C4 RID: 196 RVA: 0x00005B22 File Offset: 0x00003D22
	public InputAction FindAction(string actionNameOrId, bool throwIfNotFound = false)
	{
		return this.asset.FindAction(actionNameOrId, throwIfNotFound);
	}

	// Token: 0x060000C5 RID: 197 RVA: 0x00005B31 File Offset: 0x00003D31
	public int FindBinding(InputBinding bindingMask, out InputAction action)
	{
		return this.asset.FindBinding(bindingMask, out action);
	}

	// Token: 0x17000010 RID: 16
	// (get) Token: 0x060000C6 RID: 198 RVA: 0x00005B40 File Offset: 0x00003D40
	public PlayerControls.PlayerActions Player
	{
		get
		{
			return new PlayerControls.PlayerActions(this);
		}
	}

	// Token: 0x17000011 RID: 17
	// (get) Token: 0x060000C7 RID: 199 RVA: 0x00005B48 File Offset: 0x00003D48
	public PlayerControls.UIActions UI
	{
		get
		{
			return new PlayerControls.UIActions(this);
		}
	}

	// Token: 0x17000012 RID: 18
	// (get) Token: 0x060000C8 RID: 200 RVA: 0x00005B50 File Offset: 0x00003D50
	public InputControlScheme KeyboardMouseScheme
	{
		get
		{
			if (this.m_KeyboardMouseSchemeIndex == -1)
			{
				this.m_KeyboardMouseSchemeIndex = this.asset.FindControlSchemeIndex("Keyboard&Mouse");
			}
			return this.asset.controlSchemes[this.m_KeyboardMouseSchemeIndex];
		}
	}

	// Token: 0x17000013 RID: 19
	// (get) Token: 0x060000C9 RID: 201 RVA: 0x00005B98 File Offset: 0x00003D98
	public InputControlScheme GamepadScheme
	{
		get
		{
			if (this.m_GamepadSchemeIndex == -1)
			{
				this.m_GamepadSchemeIndex = this.asset.FindControlSchemeIndex("Gamepad");
			}
			return this.asset.controlSchemes[this.m_GamepadSchemeIndex];
		}
	}

	// Token: 0x17000014 RID: 20
	// (get) Token: 0x060000CA RID: 202 RVA: 0x00005BE0 File Offset: 0x00003DE0
	public InputControlScheme TouchScheme
	{
		get
		{
			if (this.m_TouchSchemeIndex == -1)
			{
				this.m_TouchSchemeIndex = this.asset.FindControlSchemeIndex("Touch");
			}
			return this.asset.controlSchemes[this.m_TouchSchemeIndex];
		}
	}

	// Token: 0x17000015 RID: 21
	// (get) Token: 0x060000CB RID: 203 RVA: 0x00005C28 File Offset: 0x00003E28
	public InputControlScheme JoystickScheme
	{
		get
		{
			if (this.m_JoystickSchemeIndex == -1)
			{
				this.m_JoystickSchemeIndex = this.asset.FindControlSchemeIndex("Joystick");
			}
			return this.asset.controlSchemes[this.m_JoystickSchemeIndex];
		}
	}

	// Token: 0x17000016 RID: 22
	// (get) Token: 0x060000CC RID: 204 RVA: 0x00005C70 File Offset: 0x00003E70
	public InputControlScheme XRScheme
	{
		get
		{
			if (this.m_XRSchemeIndex == -1)
			{
				this.m_XRSchemeIndex = this.asset.FindControlSchemeIndex("XR");
			}
			return this.asset.controlSchemes[this.m_XRSchemeIndex];
		}
	}

	// Token: 0x040000AB RID: 171
	private readonly InputActionMap m_Player;

	// Token: 0x040000AC RID: 172
	private List<PlayerControls.IPlayerActions> m_PlayerActionsCallbackInterfaces = new List<PlayerControls.IPlayerActions>();

	// Token: 0x040000AD RID: 173
	private readonly InputAction m_Player_Move;

	// Token: 0x040000AE RID: 174
	private readonly InputAction m_Player_LeftClick;

	// Token: 0x040000AF RID: 175
	private readonly InputAction m_Player_RightClick;

	// Token: 0x040000B0 RID: 176
	private readonly InputAction m_Player_FireHold;

	// Token: 0x040000B1 RID: 177
	private readonly InputAction m_Player_Jump;

	// Token: 0x040000B2 RID: 178
	private readonly InputAction m_Player_MoveUp;

	// Token: 0x040000B3 RID: 179
	private readonly InputAction m_Player_Run;

	// Token: 0x040000B4 RID: 180
	private readonly InputAction m_Player_MouseX;

	// Token: 0x040000B5 RID: 181
	private readonly InputAction m_Player_MouseY;

	// Token: 0x040000B6 RID: 182
	private readonly InputAction m_Player_Zoom;

	// Token: 0x040000B7 RID: 183
	private readonly InputAction m_Player_Crouch;

	// Token: 0x040000B8 RID: 184
	private readonly InputAction m_Player_Interact;

	// Token: 0x040000B9 RID: 185
	private readonly InputAction m_Player_Drop;

	// Token: 0x040000BA RID: 186
	private readonly InputAction m_Player_Reload;

	// Token: 0x040000BB RID: 187
	private readonly InputAction m_Player_LeanRight;

	// Token: 0x040000BC RID: 188
	private readonly InputAction m_Player_LeanLeft;

	// Token: 0x040000BD RID: 189
	private readonly InputAction m_Player_ChangeWeapon;

	// Token: 0x040000BE RID: 190
	private readonly InputAction m_Player_VoiceChat;

	// Token: 0x040000BF RID: 191
	private readonly InputAction m_Player_Any;

	// Token: 0x040000C0 RID: 192
	private readonly InputAction m_Player_AnyGamepad;

	// Token: 0x040000C1 RID: 193
	private readonly InputActionMap m_UI;

	// Token: 0x040000C2 RID: 194
	private List<PlayerControls.IUIActions> m_UIActionsCallbackInterfaces = new List<PlayerControls.IUIActions>();

	// Token: 0x040000C3 RID: 195
	private readonly InputAction m_UI_Navigate;

	// Token: 0x040000C4 RID: 196
	private readonly InputAction m_UI_Submit;

	// Token: 0x040000C5 RID: 197
	private readonly InputAction m_UI_Cancel;

	// Token: 0x040000C6 RID: 198
	private readonly InputAction m_UI_Point;

	// Token: 0x040000C7 RID: 199
	private readonly InputAction m_UI_Click;

	// Token: 0x040000C8 RID: 200
	private readonly InputAction m_UI_ScrollWheel;

	// Token: 0x040000C9 RID: 201
	private readonly InputAction m_UI_MiddleClick;

	// Token: 0x040000CA RID: 202
	private readonly InputAction m_UI_RightClick;

	// Token: 0x040000CB RID: 203
	private readonly InputAction m_UI_TrackedDevicePosition;

	// Token: 0x040000CC RID: 204
	private readonly InputAction m_UI_TrackedDeviceOrientation;

	// Token: 0x040000CD RID: 205
	private int m_KeyboardMouseSchemeIndex = -1;

	// Token: 0x040000CE RID: 206
	private int m_GamepadSchemeIndex = -1;

	// Token: 0x040000CF RID: 207
	private int m_TouchSchemeIndex = -1;

	// Token: 0x040000D0 RID: 208
	private int m_JoystickSchemeIndex = -1;

	// Token: 0x040000D1 RID: 209
	private int m_XRSchemeIndex = -1;

	// Token: 0x0200001D RID: 29
	public struct PlayerActions
	{
		// Token: 0x060000CD RID: 205 RVA: 0x00005CB5 File Offset: 0x00003EB5
		public PlayerActions(PlayerControls wrapper)
		{
			this.m_Wrapper = wrapper;
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x060000CE RID: 206 RVA: 0x00005CBE File Offset: 0x00003EBE
		public InputAction Move
		{
			get
			{
				return this.m_Wrapper.m_Player_Move;
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x060000CF RID: 207 RVA: 0x00005CCB File Offset: 0x00003ECB
		public InputAction LeftClick
		{
			get
			{
				return this.m_Wrapper.m_Player_LeftClick;
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x060000D0 RID: 208 RVA: 0x00005CD8 File Offset: 0x00003ED8
		public InputAction RightClick
		{
			get
			{
				return this.m_Wrapper.m_Player_RightClick;
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x060000D1 RID: 209 RVA: 0x00005CE5 File Offset: 0x00003EE5
		public InputAction FireHold
		{
			get
			{
				return this.m_Wrapper.m_Player_FireHold;
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x060000D2 RID: 210 RVA: 0x00005CF2 File Offset: 0x00003EF2
		public InputAction Jump
		{
			get
			{
				return this.m_Wrapper.m_Player_Jump;
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x060000D3 RID: 211 RVA: 0x00005CFF File Offset: 0x00003EFF
		public InputAction MoveUp
		{
			get
			{
				return this.m_Wrapper.m_Player_MoveUp;
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x060000D4 RID: 212 RVA: 0x00005D0C File Offset: 0x00003F0C
		public InputAction Run
		{
			get
			{
				return this.m_Wrapper.m_Player_Run;
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x060000D5 RID: 213 RVA: 0x00005D19 File Offset: 0x00003F19
		public InputAction MouseX
		{
			get
			{
				return this.m_Wrapper.m_Player_MouseX;
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x060000D6 RID: 214 RVA: 0x00005D26 File Offset: 0x00003F26
		public InputAction MouseY
		{
			get
			{
				return this.m_Wrapper.m_Player_MouseY;
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x060000D7 RID: 215 RVA: 0x00005D33 File Offset: 0x00003F33
		public InputAction Zoom
		{
			get
			{
				return this.m_Wrapper.m_Player_Zoom;
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x060000D8 RID: 216 RVA: 0x00005D40 File Offset: 0x00003F40
		public InputAction Crouch
		{
			get
			{
				return this.m_Wrapper.m_Player_Crouch;
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x060000D9 RID: 217 RVA: 0x00005D4D File Offset: 0x00003F4D
		public InputAction Interact
		{
			get
			{
				return this.m_Wrapper.m_Player_Interact;
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x060000DA RID: 218 RVA: 0x00005D5A File Offset: 0x00003F5A
		public InputAction Drop
		{
			get
			{
				return this.m_Wrapper.m_Player_Drop;
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x060000DB RID: 219 RVA: 0x00005D67 File Offset: 0x00003F67
		public InputAction Reload
		{
			get
			{
				return this.m_Wrapper.m_Player_Reload;
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x060000DC RID: 220 RVA: 0x00005D74 File Offset: 0x00003F74
		public InputAction LeanRight
		{
			get
			{
				return this.m_Wrapper.m_Player_LeanRight;
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x060000DD RID: 221 RVA: 0x00005D81 File Offset: 0x00003F81
		public InputAction LeanLeft
		{
			get
			{
				return this.m_Wrapper.m_Player_LeanLeft;
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x060000DE RID: 222 RVA: 0x00005D8E File Offset: 0x00003F8E
		public InputAction ChangeWeapon
		{
			get
			{
				return this.m_Wrapper.m_Player_ChangeWeapon;
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060000DF RID: 223 RVA: 0x00005D9B File Offset: 0x00003F9B
		public InputAction VoiceChat
		{
			get
			{
				return this.m_Wrapper.m_Player_VoiceChat;
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060000E0 RID: 224 RVA: 0x00005DA8 File Offset: 0x00003FA8
		public InputAction Any
		{
			get
			{
				return this.m_Wrapper.m_Player_Any;
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060000E1 RID: 225 RVA: 0x00005DB5 File Offset: 0x00003FB5
		public InputAction AnyGamepad
		{
			get
			{
				return this.m_Wrapper.m_Player_AnyGamepad;
			}
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x00005DC2 File Offset: 0x00003FC2
		public InputActionMap Get()
		{
			return this.m_Wrapper.m_Player;
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x00005DCF File Offset: 0x00003FCF
		public void Enable()
		{
			this.Get().Enable();
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x00005DDC File Offset: 0x00003FDC
		public void Disable()
		{
			this.Get().Disable();
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000E5 RID: 229 RVA: 0x00005DE9 File Offset: 0x00003FE9
		public bool enabled
		{
			get
			{
				return this.Get().enabled;
			}
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00005DF6 File Offset: 0x00003FF6
		public static implicit operator InputActionMap(PlayerControls.PlayerActions set)
		{
			return set.Get();
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x00005E00 File Offset: 0x00004000
		public void AddCallbacks(PlayerControls.IPlayerActions instance)
		{
			if (instance == null || this.m_Wrapper.m_PlayerActionsCallbackInterfaces.Contains(instance))
			{
				return;
			}
			this.m_Wrapper.m_PlayerActionsCallbackInterfaces.Add(instance);
			this.Move.started += instance.OnMove;
			this.Move.performed += instance.OnMove;
			this.Move.canceled += instance.OnMove;
			this.LeftClick.started += instance.OnLeftClick;
			this.LeftClick.performed += instance.OnLeftClick;
			this.LeftClick.canceled += instance.OnLeftClick;
			this.RightClick.started += instance.OnRightClick;
			this.RightClick.performed += instance.OnRightClick;
			this.RightClick.canceled += instance.OnRightClick;
			this.FireHold.started += instance.OnFireHold;
			this.FireHold.performed += instance.OnFireHold;
			this.FireHold.canceled += instance.OnFireHold;
			this.Jump.started += instance.OnJump;
			this.Jump.performed += instance.OnJump;
			this.Jump.canceled += instance.OnJump;
			this.MoveUp.started += instance.OnMoveUp;
			this.MoveUp.performed += instance.OnMoveUp;
			this.MoveUp.canceled += instance.OnMoveUp;
			this.Run.started += instance.OnRun;
			this.Run.performed += instance.OnRun;
			this.Run.canceled += instance.OnRun;
			this.MouseX.started += instance.OnMouseX;
			this.MouseX.performed += instance.OnMouseX;
			this.MouseX.canceled += instance.OnMouseX;
			this.MouseY.started += instance.OnMouseY;
			this.MouseY.performed += instance.OnMouseY;
			this.MouseY.canceled += instance.OnMouseY;
			this.Zoom.started += instance.OnZoom;
			this.Zoom.performed += instance.OnZoom;
			this.Zoom.canceled += instance.OnZoom;
			this.Crouch.started += instance.OnCrouch;
			this.Crouch.performed += instance.OnCrouch;
			this.Crouch.canceled += instance.OnCrouch;
			this.Interact.started += instance.OnInteract;
			this.Interact.performed += instance.OnInteract;
			this.Interact.canceled += instance.OnInteract;
			this.Drop.started += instance.OnDrop;
			this.Drop.performed += instance.OnDrop;
			this.Drop.canceled += instance.OnDrop;
			this.Reload.started += instance.OnReload;
			this.Reload.performed += instance.OnReload;
			this.Reload.canceled += instance.OnReload;
			this.LeanRight.started += instance.OnLeanRight;
			this.LeanRight.performed += instance.OnLeanRight;
			this.LeanRight.canceled += instance.OnLeanRight;
			this.LeanLeft.started += instance.OnLeanLeft;
			this.LeanLeft.performed += instance.OnLeanLeft;
			this.LeanLeft.canceled += instance.OnLeanLeft;
			this.ChangeWeapon.started += instance.OnChangeWeapon;
			this.ChangeWeapon.performed += instance.OnChangeWeapon;
			this.ChangeWeapon.canceled += instance.OnChangeWeapon;
			this.VoiceChat.started += instance.OnVoiceChat;
			this.VoiceChat.performed += instance.OnVoiceChat;
			this.VoiceChat.canceled += instance.OnVoiceChat;
			this.Any.started += instance.OnAny;
			this.Any.performed += instance.OnAny;
			this.Any.canceled += instance.OnAny;
			this.AnyGamepad.started += instance.OnAnyGamepad;
			this.AnyGamepad.performed += instance.OnAnyGamepad;
			this.AnyGamepad.canceled += instance.OnAnyGamepad;
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x000063D8 File Offset: 0x000045D8
		private void UnregisterCallbacks(PlayerControls.IPlayerActions instance)
		{
			this.Move.started -= instance.OnMove;
			this.Move.performed -= instance.OnMove;
			this.Move.canceled -= instance.OnMove;
			this.LeftClick.started -= instance.OnLeftClick;
			this.LeftClick.performed -= instance.OnLeftClick;
			this.LeftClick.canceled -= instance.OnLeftClick;
			this.RightClick.started -= instance.OnRightClick;
			this.RightClick.performed -= instance.OnRightClick;
			this.RightClick.canceled -= instance.OnRightClick;
			this.FireHold.started -= instance.OnFireHold;
			this.FireHold.performed -= instance.OnFireHold;
			this.FireHold.canceled -= instance.OnFireHold;
			this.Jump.started -= instance.OnJump;
			this.Jump.performed -= instance.OnJump;
			this.Jump.canceled -= instance.OnJump;
			this.MoveUp.started -= instance.OnMoveUp;
			this.MoveUp.performed -= instance.OnMoveUp;
			this.MoveUp.canceled -= instance.OnMoveUp;
			this.Run.started -= instance.OnRun;
			this.Run.performed -= instance.OnRun;
			this.Run.canceled -= instance.OnRun;
			this.MouseX.started -= instance.OnMouseX;
			this.MouseX.performed -= instance.OnMouseX;
			this.MouseX.canceled -= instance.OnMouseX;
			this.MouseY.started -= instance.OnMouseY;
			this.MouseY.performed -= instance.OnMouseY;
			this.MouseY.canceled -= instance.OnMouseY;
			this.Zoom.started -= instance.OnZoom;
			this.Zoom.performed -= instance.OnZoom;
			this.Zoom.canceled -= instance.OnZoom;
			this.Crouch.started -= instance.OnCrouch;
			this.Crouch.performed -= instance.OnCrouch;
			this.Crouch.canceled -= instance.OnCrouch;
			this.Interact.started -= instance.OnInteract;
			this.Interact.performed -= instance.OnInteract;
			this.Interact.canceled -= instance.OnInteract;
			this.Drop.started -= instance.OnDrop;
			this.Drop.performed -= instance.OnDrop;
			this.Drop.canceled -= instance.OnDrop;
			this.Reload.started -= instance.OnReload;
			this.Reload.performed -= instance.OnReload;
			this.Reload.canceled -= instance.OnReload;
			this.LeanRight.started -= instance.OnLeanRight;
			this.LeanRight.performed -= instance.OnLeanRight;
			this.LeanRight.canceled -= instance.OnLeanRight;
			this.LeanLeft.started -= instance.OnLeanLeft;
			this.LeanLeft.performed -= instance.OnLeanLeft;
			this.LeanLeft.canceled -= instance.OnLeanLeft;
			this.ChangeWeapon.started -= instance.OnChangeWeapon;
			this.ChangeWeapon.performed -= instance.OnChangeWeapon;
			this.ChangeWeapon.canceled -= instance.OnChangeWeapon;
			this.VoiceChat.started -= instance.OnVoiceChat;
			this.VoiceChat.performed -= instance.OnVoiceChat;
			this.VoiceChat.canceled -= instance.OnVoiceChat;
			this.Any.started -= instance.OnAny;
			this.Any.performed -= instance.OnAny;
			this.Any.canceled -= instance.OnAny;
			this.AnyGamepad.started -= instance.OnAnyGamepad;
			this.AnyGamepad.performed -= instance.OnAnyGamepad;
			this.AnyGamepad.canceled -= instance.OnAnyGamepad;
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x00006985 File Offset: 0x00004B85
		public void RemoveCallbacks(PlayerControls.IPlayerActions instance)
		{
			if (this.m_Wrapper.m_PlayerActionsCallbackInterfaces.Remove(instance))
			{
				this.UnregisterCallbacks(instance);
			}
		}

		// Token: 0x060000EA RID: 234 RVA: 0x000069A4 File Offset: 0x00004BA4
		public void SetCallbacks(PlayerControls.IPlayerActions instance)
		{
			foreach (PlayerControls.IPlayerActions instance2 in this.m_Wrapper.m_PlayerActionsCallbackInterfaces)
			{
				this.UnregisterCallbacks(instance2);
			}
			this.m_Wrapper.m_PlayerActionsCallbackInterfaces.Clear();
			this.AddCallbacks(instance);
		}

		// Token: 0x040000D2 RID: 210
		private PlayerControls m_Wrapper;
	}

	// Token: 0x0200001E RID: 30
	public struct UIActions
	{
		// Token: 0x060000EB RID: 235 RVA: 0x00006A14 File Offset: 0x00004C14
		public UIActions(PlayerControls wrapper)
		{
			this.m_Wrapper = wrapper;
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060000EC RID: 236 RVA: 0x00006A1D File Offset: 0x00004C1D
		public InputAction Navigate
		{
			get
			{
				return this.m_Wrapper.m_UI_Navigate;
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060000ED RID: 237 RVA: 0x00006A2A File Offset: 0x00004C2A
		public InputAction Submit
		{
			get
			{
				return this.m_Wrapper.m_UI_Submit;
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000EE RID: 238 RVA: 0x00006A37 File Offset: 0x00004C37
		public InputAction Cancel
		{
			get
			{
				return this.m_Wrapper.m_UI_Cancel;
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000EF RID: 239 RVA: 0x00006A44 File Offset: 0x00004C44
		public InputAction Point
		{
			get
			{
				return this.m_Wrapper.m_UI_Point;
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000F0 RID: 240 RVA: 0x00006A51 File Offset: 0x00004C51
		public InputAction Click
		{
			get
			{
				return this.m_Wrapper.m_UI_Click;
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000F1 RID: 241 RVA: 0x00006A5E File Offset: 0x00004C5E
		public InputAction ScrollWheel
		{
			get
			{
				return this.m_Wrapper.m_UI_ScrollWheel;
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000F2 RID: 242 RVA: 0x00006A6B File Offset: 0x00004C6B
		public InputAction MiddleClick
		{
			get
			{
				return this.m_Wrapper.m_UI_MiddleClick;
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000F3 RID: 243 RVA: 0x00006A78 File Offset: 0x00004C78
		public InputAction RightClick
		{
			get
			{
				return this.m_Wrapper.m_UI_RightClick;
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060000F4 RID: 244 RVA: 0x00006A85 File Offset: 0x00004C85
		public InputAction TrackedDevicePosition
		{
			get
			{
				return this.m_Wrapper.m_UI_TrackedDevicePosition;
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060000F5 RID: 245 RVA: 0x00006A92 File Offset: 0x00004C92
		public InputAction TrackedDeviceOrientation
		{
			get
			{
				return this.m_Wrapper.m_UI_TrackedDeviceOrientation;
			}
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x00006A9F File Offset: 0x00004C9F
		public InputActionMap Get()
		{
			return this.m_Wrapper.m_UI;
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x00006AAC File Offset: 0x00004CAC
		public void Enable()
		{
			this.Get().Enable();
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x00006AB9 File Offset: 0x00004CB9
		public void Disable()
		{
			this.Get().Disable();
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060000F9 RID: 249 RVA: 0x00006AC6 File Offset: 0x00004CC6
		public bool enabled
		{
			get
			{
				return this.Get().enabled;
			}
		}

		// Token: 0x060000FA RID: 250 RVA: 0x00006AD3 File Offset: 0x00004CD3
		public static implicit operator InputActionMap(PlayerControls.UIActions set)
		{
			return set.Get();
		}

		// Token: 0x060000FB RID: 251 RVA: 0x00006ADC File Offset: 0x00004CDC
		public void AddCallbacks(PlayerControls.IUIActions instance)
		{
			if (instance == null || this.m_Wrapper.m_UIActionsCallbackInterfaces.Contains(instance))
			{
				return;
			}
			this.m_Wrapper.m_UIActionsCallbackInterfaces.Add(instance);
			this.Navigate.started += instance.OnNavigate;
			this.Navigate.performed += instance.OnNavigate;
			this.Navigate.canceled += instance.OnNavigate;
			this.Submit.started += instance.OnSubmit;
			this.Submit.performed += instance.OnSubmit;
			this.Submit.canceled += instance.OnSubmit;
			this.Cancel.started += instance.OnCancel;
			this.Cancel.performed += instance.OnCancel;
			this.Cancel.canceled += instance.OnCancel;
			this.Point.started += instance.OnPoint;
			this.Point.performed += instance.OnPoint;
			this.Point.canceled += instance.OnPoint;
			this.Click.started += instance.OnClick;
			this.Click.performed += instance.OnClick;
			this.Click.canceled += instance.OnClick;
			this.ScrollWheel.started += instance.OnScrollWheel;
			this.ScrollWheel.performed += instance.OnScrollWheel;
			this.ScrollWheel.canceled += instance.OnScrollWheel;
			this.MiddleClick.started += instance.OnMiddleClick;
			this.MiddleClick.performed += instance.OnMiddleClick;
			this.MiddleClick.canceled += instance.OnMiddleClick;
			this.RightClick.started += instance.OnRightClick;
			this.RightClick.performed += instance.OnRightClick;
			this.RightClick.canceled += instance.OnRightClick;
			this.TrackedDevicePosition.started += instance.OnTrackedDevicePosition;
			this.TrackedDevicePosition.performed += instance.OnTrackedDevicePosition;
			this.TrackedDevicePosition.canceled += instance.OnTrackedDevicePosition;
			this.TrackedDeviceOrientation.started += instance.OnTrackedDeviceOrientation;
			this.TrackedDeviceOrientation.performed += instance.OnTrackedDeviceOrientation;
			this.TrackedDeviceOrientation.canceled += instance.OnTrackedDeviceOrientation;
		}

		// Token: 0x060000FC RID: 252 RVA: 0x00006DE4 File Offset: 0x00004FE4
		private void UnregisterCallbacks(PlayerControls.IUIActions instance)
		{
			this.Navigate.started -= instance.OnNavigate;
			this.Navigate.performed -= instance.OnNavigate;
			this.Navigate.canceled -= instance.OnNavigate;
			this.Submit.started -= instance.OnSubmit;
			this.Submit.performed -= instance.OnSubmit;
			this.Submit.canceled -= instance.OnSubmit;
			this.Cancel.started -= instance.OnCancel;
			this.Cancel.performed -= instance.OnCancel;
			this.Cancel.canceled -= instance.OnCancel;
			this.Point.started -= instance.OnPoint;
			this.Point.performed -= instance.OnPoint;
			this.Point.canceled -= instance.OnPoint;
			this.Click.started -= instance.OnClick;
			this.Click.performed -= instance.OnClick;
			this.Click.canceled -= instance.OnClick;
			this.ScrollWheel.started -= instance.OnScrollWheel;
			this.ScrollWheel.performed -= instance.OnScrollWheel;
			this.ScrollWheel.canceled -= instance.OnScrollWheel;
			this.MiddleClick.started -= instance.OnMiddleClick;
			this.MiddleClick.performed -= instance.OnMiddleClick;
			this.MiddleClick.canceled -= instance.OnMiddleClick;
			this.RightClick.started -= instance.OnRightClick;
			this.RightClick.performed -= instance.OnRightClick;
			this.RightClick.canceled -= instance.OnRightClick;
			this.TrackedDevicePosition.started -= instance.OnTrackedDevicePosition;
			this.TrackedDevicePosition.performed -= instance.OnTrackedDevicePosition;
			this.TrackedDevicePosition.canceled -= instance.OnTrackedDevicePosition;
			this.TrackedDeviceOrientation.started -= instance.OnTrackedDeviceOrientation;
			this.TrackedDeviceOrientation.performed -= instance.OnTrackedDeviceOrientation;
			this.TrackedDeviceOrientation.canceled -= instance.OnTrackedDeviceOrientation;
		}

		// Token: 0x060000FD RID: 253 RVA: 0x000070C1 File Offset: 0x000052C1
		public void RemoveCallbacks(PlayerControls.IUIActions instance)
		{
			if (this.m_Wrapper.m_UIActionsCallbackInterfaces.Remove(instance))
			{
				this.UnregisterCallbacks(instance);
			}
		}

		// Token: 0x060000FE RID: 254 RVA: 0x000070E0 File Offset: 0x000052E0
		public void SetCallbacks(PlayerControls.IUIActions instance)
		{
			foreach (PlayerControls.IUIActions instance2 in this.m_Wrapper.m_UIActionsCallbackInterfaces)
			{
				this.UnregisterCallbacks(instance2);
			}
			this.m_Wrapper.m_UIActionsCallbackInterfaces.Clear();
			this.AddCallbacks(instance);
		}

		// Token: 0x040000D3 RID: 211
		private PlayerControls m_Wrapper;
	}

	// Token: 0x0200001F RID: 31
	public interface IPlayerActions
	{
		// Token: 0x060000FF RID: 255
		void OnMove(InputAction.CallbackContext context);

		// Token: 0x06000100 RID: 256
		void OnLeftClick(InputAction.CallbackContext context);

		// Token: 0x06000101 RID: 257
		void OnRightClick(InputAction.CallbackContext context);

		// Token: 0x06000102 RID: 258
		void OnFireHold(InputAction.CallbackContext context);

		// Token: 0x06000103 RID: 259
		void OnJump(InputAction.CallbackContext context);

		// Token: 0x06000104 RID: 260
		void OnMoveUp(InputAction.CallbackContext context);

		// Token: 0x06000105 RID: 261
		void OnRun(InputAction.CallbackContext context);

		// Token: 0x06000106 RID: 262
		void OnMouseX(InputAction.CallbackContext context);

		// Token: 0x06000107 RID: 263
		void OnMouseY(InputAction.CallbackContext context);

		// Token: 0x06000108 RID: 264
		void OnZoom(InputAction.CallbackContext context);

		// Token: 0x06000109 RID: 265
		void OnCrouch(InputAction.CallbackContext context);

		// Token: 0x0600010A RID: 266
		void OnInteract(InputAction.CallbackContext context);

		// Token: 0x0600010B RID: 267
		void OnDrop(InputAction.CallbackContext context);

		// Token: 0x0600010C RID: 268
		void OnReload(InputAction.CallbackContext context);

		// Token: 0x0600010D RID: 269
		void OnLeanRight(InputAction.CallbackContext context);

		// Token: 0x0600010E RID: 270
		void OnLeanLeft(InputAction.CallbackContext context);

		// Token: 0x0600010F RID: 271
		void OnChangeWeapon(InputAction.CallbackContext context);

		// Token: 0x06000110 RID: 272
		void OnVoiceChat(InputAction.CallbackContext context);

		// Token: 0x06000111 RID: 273
		void OnAny(InputAction.CallbackContext context);

		// Token: 0x06000112 RID: 274
		void OnAnyGamepad(InputAction.CallbackContext context);
	}

	// Token: 0x02000020 RID: 32
	public interface IUIActions
	{
		// Token: 0x06000113 RID: 275
		void OnNavigate(InputAction.CallbackContext context);

		// Token: 0x06000114 RID: 276
		void OnSubmit(InputAction.CallbackContext context);

		// Token: 0x06000115 RID: 277
		void OnCancel(InputAction.CallbackContext context);

		// Token: 0x06000116 RID: 278
		void OnPoint(InputAction.CallbackContext context);

		// Token: 0x06000117 RID: 279
		void OnClick(InputAction.CallbackContext context);

		// Token: 0x06000118 RID: 280
		void OnScrollWheel(InputAction.CallbackContext context);

		// Token: 0x06000119 RID: 281
		void OnMiddleClick(InputAction.CallbackContext context);

		// Token: 0x0600011A RID: 282
		void OnRightClick(InputAction.CallbackContext context);

		// Token: 0x0600011B RID: 283
		void OnTrackedDevicePosition(InputAction.CallbackContext context);

		// Token: 0x0600011C RID: 284
		void OnTrackedDeviceOrientation(InputAction.CallbackContext context);
	}
}
