using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem.Utilities;

namespace UnityEngine.InputSystem
{
	// Token: 0x020001C8 RID: 456
	public class CustomUiInput : IInputActionCollection2, IInputActionCollection, IEnumerable<InputAction>, IEnumerable, IDisposable
	{
		// Token: 0x17000106 RID: 262
		// (get) Token: 0x060011DC RID: 4572 RVA: 0x00071E81 File Offset: 0x00070081
		public InputActionAsset asset { get; }

		// Token: 0x060011DD RID: 4573 RVA: 0x00071E8C File Offset: 0x0007008C
		public CustomUiInput()
		{
			this.asset = InputActionAsset.FromJson("{\n    \"name\": \"CustomUiInput\",\n    \"maps\": [\n        {\n            \"name\": \"Player\",\n            \"id\": \"df70fa95-8a34-4494-b137-73ab6b9c7d37\",\n            \"actions\": [\n                {\n                    \"name\": \"Move\",\n                    \"type\": \"Value\",\n                    \"id\": \"351f2ccd-1f9f-44bf-9bec-d62ac5c5f408\",\n                    \"expectedControlType\": \"Vector2\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": true\n                },\n                {\n                    \"name\": \"Look\",\n                    \"type\": \"Value\",\n                    \"id\": \"6b444451-8a00-4d00-a97e-f47457f736a8\",\n                    \"expectedControlType\": \"Vector2\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": true\n                },\n                {\n                    \"name\": \"Fire\",\n                    \"type\": \"Button\",\n                    \"id\": \"6c2ab1b8-8984-453a-af3d-a3c78ae1679a\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                }\n            ],\n            \"bindings\": [\n                {\n                    \"name\": \"\",\n                    \"id\": \"978bfe49-cc26-4a3d-ab7b-7d7a29327403\",\n                    \"path\": \"<Gamepad>/leftStick\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \";Gamepad\",\n                    \"action\": \"Move\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"WASD\",\n                    \"id\": \"00ca640b-d935-4593-8157-c05846ea39b3\",\n                    \"path\": \"Dpad\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"Move\",\n                    \"isComposite\": true,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"up\",\n                    \"id\": \"e2062cb9-1b15-46a2-838c-2f8d72a0bdd9\",\n                    \"path\": \"<Keyboard>/w\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \";Keyboard&Mouse\",\n                    \"action\": \"Move\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"up\",\n                    \"id\": \"8180e8bd-4097-4f4e-ab88-4523101a6ce9\",\n                    \"path\": \"<Keyboard>/upArrow\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \";Keyboard&Mouse\",\n                    \"action\": \"Move\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"down\",\n                    \"id\": \"320bffee-a40b-4347-ac70-c210eb8bc73a\",\n                    \"path\": \"<Keyboard>/s\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \";Keyboard&Mouse\",\n                    \"action\": \"Move\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"down\",\n                    \"id\": \"1c5327b5-f71c-4f60-99c7-4e737386f1d1\",\n                    \"path\": \"<Keyboard>/downArrow\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \";Keyboard&Mouse\",\n                    \"action\": \"Move\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"left\",\n                    \"id\": \"d2581a9b-1d11-4566-b27d-b92aff5fabbc\",\n                    \"path\": \"<Keyboard>/a\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \";Keyboard&Mouse\",\n                    \"action\": \"Move\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"left\",\n                    \"id\": \"2e46982e-44cc-431b-9f0b-c11910bf467a\",\n                    \"path\": \"<Keyboard>/leftArrow\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \";Keyboard&Mouse\",\n                    \"action\": \"Move\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"right\",\n                    \"id\": \"fcfe95b8-67b9-4526-84b5-5d0bc98d6400\",\n                    \"path\": \"<Keyboard>/d\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \";Keyboard&Mouse\",\n                    \"action\": \"Move\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"right\",\n                    \"id\": \"77bff152-3580-4b21-b6de-dcd0c7e41164\",\n                    \"path\": \"<Keyboard>/rightArrow\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \";Keyboard&Mouse\",\n                    \"action\": \"Move\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"1635d3fe-58b6-4ba9-a4e2-f4b964f6b5c8\",\n                    \"path\": \"<XRController>/{Primary2DAxis}\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"XR\",\n                    \"action\": \"Move\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"3ea4d645-4504-4529-b061-ab81934c3752\",\n                    \"path\": \"<Joystick>/stick\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Joystick\",\n                    \"action\": \"Move\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"c1f7a91b-d0fd-4a62-997e-7fb9b69bf235\",\n                    \"path\": \"<Gamepad>/rightStick\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \";Gamepad\",\n                    \"action\": \"Look\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"8c8e490b-c610-4785-884f-f04217b23ca4\",\n                    \"path\": \"<Pointer>/delta\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \";Keyboard&Mouse;Touch\",\n                    \"action\": \"Look\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"3e5f5442-8668-4b27-a940-df99bad7e831\",\n                    \"path\": \"<Joystick>/{Hatswitch}\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Joystick\",\n                    \"action\": \"Look\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"143bb1cd-cc10-4eca-a2f0-a3664166fe91\",\n                    \"path\": \"<Gamepad>/rightTrigger\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \";Gamepad\",\n                    \"action\": \"Fire\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"05f6913d-c316-48b2-a6bb-e225f14c7960\",\n                    \"path\": \"<Mouse>/leftButton\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \";Keyboard&Mouse\",\n                    \"action\": \"Fire\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"886e731e-7071-4ae4-95c0-e61739dad6fd\",\n                    \"path\": \"<Touchscreen>/primaryTouch/tap\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \";Touch\",\n                    \"action\": \"Fire\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"ee3d0cd2-254e-47a7-a8cb-bc94d9658c54\",\n                    \"path\": \"<Joystick>/trigger\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Joystick\",\n                    \"action\": \"Fire\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"8255d333-5683-4943-a58a-ccb207ff1dce\",\n                    \"path\": \"<XRController>/{PrimaryAction}\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"XR\",\n                    \"action\": \"Fire\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                }\n            ]\n        },\n        {\n            \"name\": \"UI\",\n            \"id\": \"272f6d14-89ba-496f-b7ff-215263d3219f\",\n            \"actions\": [\n                {\n                    \"name\": \"Navigate\",\n                    \"type\": \"PassThrough\",\n                    \"id\": \"c95b2375-e6d9-4b88-9c4c-c5e76515df4b\",\n                    \"expectedControlType\": \"Vector2\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"Submit\",\n                    \"type\": \"Button\",\n                    \"id\": \"7607c7b6-cd76-4816-beef-bd0341cfe950\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"Cancel\",\n                    \"type\": \"Button\",\n                    \"id\": \"15cef263-9014-4fd5-94d9-4e4a6234a6ef\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"Point\",\n                    \"type\": \"PassThrough\",\n                    \"id\": \"32b35790-4ed0-4e9a-aa41-69ac6d629449\",\n                    \"expectedControlType\": \"Vector2\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": true\n                },\n                {\n                    \"name\": \"Click\",\n                    \"type\": \"PassThrough\",\n                    \"id\": \"3c7022bf-7922-4f7c-a998-c437916075ad\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": true\n                },\n                {\n                    \"name\": \"ScrollWheel\",\n                    \"type\": \"PassThrough\",\n                    \"id\": \"0489e84a-4833-4c40-bfae-cea84b696689\",\n                    \"expectedControlType\": \"Vector2\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"MiddleClick\",\n                    \"type\": \"PassThrough\",\n                    \"id\": \"dad70c86-b58c-4b17-88ad-f5e53adf419e\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"RightClick\",\n                    \"type\": \"PassThrough\",\n                    \"id\": \"44b200b1-1557-4083-816c-b22cbdf77ddf\",\n                    \"expectedControlType\": \"Button\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"TrackedDevicePosition\",\n                    \"type\": \"PassThrough\",\n                    \"id\": \"24908448-c609-4bc3-a128-ea258674378a\",\n                    \"expectedControlType\": \"Vector3\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                },\n                {\n                    \"name\": \"TrackedDeviceOrientation\",\n                    \"type\": \"PassThrough\",\n                    \"id\": \"9caa3d8a-6b2f-4e8e-8bad-6ede561bd9be\",\n                    \"expectedControlType\": \"Quaternion\",\n                    \"processors\": \"\",\n                    \"interactions\": \"\",\n                    \"initialStateCheck\": false\n                }\n            ],\n            \"bindings\": [\n                {\n                    \"name\": \"Gamepad\",\n                    \"id\": \"809f371f-c5e2-4e7a-83a1-d867598f40dd\",\n                    \"path\": \"2DVector\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"Navigate\",\n                    \"isComposite\": true,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"up\",\n                    \"id\": \"14a5d6e8-4aaf-4119-a9ef-34b8c2c548bf\",\n                    \"path\": \"<Gamepad>/leftStick/up\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \";Gamepad\",\n                    \"action\": \"Navigate\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"up\",\n                    \"id\": \"9144cbe6-05e1-4687-a6d7-24f99d23dd81\",\n                    \"path\": \"<Gamepad>/rightStick/up\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \";Gamepad\",\n                    \"action\": \"Navigate\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"down\",\n                    \"id\": \"2db08d65-c5fb-421b-983f-c71163608d67\",\n                    \"path\": \"<Gamepad>/leftStick/down\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \";Gamepad\",\n                    \"action\": \"Navigate\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"down\",\n                    \"id\": \"58748904-2ea9-4a80-8579-b500e6a76df8\",\n                    \"path\": \"<Gamepad>/rightStick/down\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \";Gamepad\",\n                    \"action\": \"Navigate\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"left\",\n                    \"id\": \"8ba04515-75aa-45de-966d-393d9bbd1c14\",\n                    \"path\": \"<Gamepad>/leftStick/left\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \";Gamepad\",\n                    \"action\": \"Navigate\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"left\",\n                    \"id\": \"712e721c-bdfb-4b23-a86c-a0d9fcfea921\",\n                    \"path\": \"<Gamepad>/rightStick/left\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \";Gamepad\",\n                    \"action\": \"Navigate\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"right\",\n                    \"id\": \"fcd248ae-a788-4676-a12e-f4d81205600b\",\n                    \"path\": \"<Gamepad>/leftStick/right\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \";Gamepad\",\n                    \"action\": \"Navigate\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"right\",\n                    \"id\": \"1f04d9bc-c50b-41a1-bfcc-afb75475ec20\",\n                    \"path\": \"<Gamepad>/rightStick/right\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \";Gamepad\",\n                    \"action\": \"Navigate\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"\",\n                    \"id\": \"fb8277d4-c5cd-4663-9dc7-ee3f0b506d90\",\n                    \"path\": \"<Gamepad>/dpad\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \";Gamepad\",\n                    \"action\": \"Navigate\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"Joystick\",\n                    \"id\": \"e25d9774-381c-4a61-b47c-7b6b299ad9f9\",\n                    \"path\": \"2DVector\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"\",\n                    \"action\": \"Navigate\",\n                    \"isComposite\": true,\n                    \"isPartOfComposite\": false\n                },\n                {\n                    \"name\": \"up\",\n                    \"id\": \"3db53b26-6601-41be-9887-63ac74e79d19\",\n                    \"path\": \"<Joystick>/stick/up\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Joystick\",\n                    \"action\": \"Navigate\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"down\",\n                    \"id\": \"0cb3e13e-3d90-4178-8ae6-d9c5501d653f\",\n                    \"path\": \"<Joystick>/stick/down\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Joystick\",\n                    \"action\": \"Navigate\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n                },\n                {\n                    \"name\": \"left\",\n                    \"id\": \"0392d399-f6dd-4c82-8062-c1e9c0d34835\",\n                    \"path\": \"<Joystick>/stick/left\",\n                    \"interactions\": \"\",\n                    \"processors\": \"\",\n                    \"groups\": \"Joystick\",\n                    \"action\": \"Navigate\",\n                    \"isComposite\": false,\n                    \"isPartOfComposite\": true\n         [...string is too long...]");
			this.m_Player = this.asset.FindActionMap("Player", true);
			this.m_Player_Move = this.m_Player.FindAction("Move", true);
			this.m_Player_Look = this.m_Player.FindAction("Look", true);
			this.m_Player_Fire = this.m_Player.FindAction("Fire", true);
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

		// Token: 0x060011DE RID: 4574 RVA: 0x00072041 File Offset: 0x00070241
		public void Dispose()
		{
			Object.Destroy(this.asset);
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x060011DF RID: 4575 RVA: 0x0007204E File Offset: 0x0007024E
		// (set) Token: 0x060011E0 RID: 4576 RVA: 0x0007205B File Offset: 0x0007025B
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

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x060011E1 RID: 4577 RVA: 0x00072069 File Offset: 0x00070269
		// (set) Token: 0x060011E2 RID: 4578 RVA: 0x00072076 File Offset: 0x00070276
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

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x060011E3 RID: 4579 RVA: 0x00072084 File Offset: 0x00070284
		public ReadOnlyArray<InputControlScheme> controlSchemes
		{
			get
			{
				return this.asset.controlSchemes;
			}
		}

		// Token: 0x060011E4 RID: 4580 RVA: 0x00072091 File Offset: 0x00070291
		public bool Contains(InputAction action)
		{
			return this.asset.Contains(action);
		}

		// Token: 0x060011E5 RID: 4581 RVA: 0x0007209F File Offset: 0x0007029F
		public IEnumerator<InputAction> GetEnumerator()
		{
			return this.asset.GetEnumerator();
		}

		// Token: 0x060011E6 RID: 4582 RVA: 0x000720AC File Offset: 0x000702AC
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x060011E7 RID: 4583 RVA: 0x000720B4 File Offset: 0x000702B4
		public void Enable()
		{
			this.asset.Enable();
		}

		// Token: 0x060011E8 RID: 4584 RVA: 0x000720C1 File Offset: 0x000702C1
		public void Disable()
		{
			this.asset.Disable();
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x060011E9 RID: 4585 RVA: 0x000720CE File Offset: 0x000702CE
		public IEnumerable<InputBinding> bindings
		{
			get
			{
				return this.asset.bindings;
			}
		}

		// Token: 0x060011EA RID: 4586 RVA: 0x000720DB File Offset: 0x000702DB
		public InputAction FindAction(string actionNameOrId, bool throwIfNotFound = false)
		{
			return this.asset.FindAction(actionNameOrId, throwIfNotFound);
		}

		// Token: 0x060011EB RID: 4587 RVA: 0x000720EA File Offset: 0x000702EA
		public int FindBinding(InputBinding bindingMask, out InputAction action)
		{
			return this.asset.FindBinding(bindingMask, out action);
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x060011EC RID: 4588 RVA: 0x000720F9 File Offset: 0x000702F9
		public CustomUiInput.PlayerActions Player
		{
			get
			{
				return new CustomUiInput.PlayerActions(this);
			}
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x060011ED RID: 4589 RVA: 0x00072101 File Offset: 0x00070301
		public CustomUiInput.UIActions UI
		{
			get
			{
				return new CustomUiInput.UIActions(this);
			}
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x060011EE RID: 4590 RVA: 0x0007210C File Offset: 0x0007030C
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

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x060011EF RID: 4591 RVA: 0x00072154 File Offset: 0x00070354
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

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x060011F0 RID: 4592 RVA: 0x0007219C File Offset: 0x0007039C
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

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x060011F1 RID: 4593 RVA: 0x000721E4 File Offset: 0x000703E4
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

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x060011F2 RID: 4594 RVA: 0x0007222C File Offset: 0x0007042C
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

		// Token: 0x0400104E RID: 4174
		private readonly InputActionMap m_Player;

		// Token: 0x0400104F RID: 4175
		private List<CustomUiInput.IPlayerActions> m_PlayerActionsCallbackInterfaces = new List<CustomUiInput.IPlayerActions>();

		// Token: 0x04001050 RID: 4176
		private readonly InputAction m_Player_Move;

		// Token: 0x04001051 RID: 4177
		private readonly InputAction m_Player_Look;

		// Token: 0x04001052 RID: 4178
		private readonly InputAction m_Player_Fire;

		// Token: 0x04001053 RID: 4179
		private readonly InputActionMap m_UI;

		// Token: 0x04001054 RID: 4180
		private List<CustomUiInput.IUIActions> m_UIActionsCallbackInterfaces = new List<CustomUiInput.IUIActions>();

		// Token: 0x04001055 RID: 4181
		private readonly InputAction m_UI_Navigate;

		// Token: 0x04001056 RID: 4182
		private readonly InputAction m_UI_Submit;

		// Token: 0x04001057 RID: 4183
		private readonly InputAction m_UI_Cancel;

		// Token: 0x04001058 RID: 4184
		private readonly InputAction m_UI_Point;

		// Token: 0x04001059 RID: 4185
		private readonly InputAction m_UI_Click;

		// Token: 0x0400105A RID: 4186
		private readonly InputAction m_UI_ScrollWheel;

		// Token: 0x0400105B RID: 4187
		private readonly InputAction m_UI_MiddleClick;

		// Token: 0x0400105C RID: 4188
		private readonly InputAction m_UI_RightClick;

		// Token: 0x0400105D RID: 4189
		private readonly InputAction m_UI_TrackedDevicePosition;

		// Token: 0x0400105E RID: 4190
		private readonly InputAction m_UI_TrackedDeviceOrientation;

		// Token: 0x0400105F RID: 4191
		private int m_KeyboardMouseSchemeIndex = -1;

		// Token: 0x04001060 RID: 4192
		private int m_GamepadSchemeIndex = -1;

		// Token: 0x04001061 RID: 4193
		private int m_TouchSchemeIndex = -1;

		// Token: 0x04001062 RID: 4194
		private int m_JoystickSchemeIndex = -1;

		// Token: 0x04001063 RID: 4195
		private int m_XRSchemeIndex = -1;

		// Token: 0x020001C9 RID: 457
		public struct PlayerActions
		{
			// Token: 0x060011F3 RID: 4595 RVA: 0x00072271 File Offset: 0x00070471
			public PlayerActions(CustomUiInput wrapper)
			{
				this.m_Wrapper = wrapper;
			}

			// Token: 0x17000112 RID: 274
			// (get) Token: 0x060011F4 RID: 4596 RVA: 0x0007227A File Offset: 0x0007047A
			public InputAction Move
			{
				get
				{
					return this.m_Wrapper.m_Player_Move;
				}
			}

			// Token: 0x17000113 RID: 275
			// (get) Token: 0x060011F5 RID: 4597 RVA: 0x00072287 File Offset: 0x00070487
			public InputAction Look
			{
				get
				{
					return this.m_Wrapper.m_Player_Look;
				}
			}

			// Token: 0x17000114 RID: 276
			// (get) Token: 0x060011F6 RID: 4598 RVA: 0x00072294 File Offset: 0x00070494
			public InputAction Fire
			{
				get
				{
					return this.m_Wrapper.m_Player_Fire;
				}
			}

			// Token: 0x060011F7 RID: 4599 RVA: 0x000722A1 File Offset: 0x000704A1
			public InputActionMap Get()
			{
				return this.m_Wrapper.m_Player;
			}

			// Token: 0x060011F8 RID: 4600 RVA: 0x000722AE File Offset: 0x000704AE
			public void Enable()
			{
				this.Get().Enable();
			}

			// Token: 0x060011F9 RID: 4601 RVA: 0x000722BB File Offset: 0x000704BB
			public void Disable()
			{
				this.Get().Disable();
			}

			// Token: 0x17000115 RID: 277
			// (get) Token: 0x060011FA RID: 4602 RVA: 0x000722C8 File Offset: 0x000704C8
			public bool enabled
			{
				get
				{
					return this.Get().enabled;
				}
			}

			// Token: 0x060011FB RID: 4603 RVA: 0x000722D5 File Offset: 0x000704D5
			public static implicit operator InputActionMap(CustomUiInput.PlayerActions set)
			{
				return set.Get();
			}

			// Token: 0x060011FC RID: 4604 RVA: 0x000722E0 File Offset: 0x000704E0
			public void AddCallbacks(CustomUiInput.IPlayerActions instance)
			{
				if (instance == null || this.m_Wrapper.m_PlayerActionsCallbackInterfaces.Contains(instance))
				{
					return;
				}
				this.m_Wrapper.m_PlayerActionsCallbackInterfaces.Add(instance);
				this.Move.started += instance.OnMove;
				this.Move.performed += instance.OnMove;
				this.Move.canceled += instance.OnMove;
				this.Look.started += instance.OnLook;
				this.Look.performed += instance.OnLook;
				this.Look.canceled += instance.OnLook;
				this.Fire.started += instance.OnFire;
				this.Fire.performed += instance.OnFire;
				this.Fire.canceled += instance.OnFire;
			}

			// Token: 0x060011FD RID: 4605 RVA: 0x000723F0 File Offset: 0x000705F0
			private void UnregisterCallbacks(CustomUiInput.IPlayerActions instance)
			{
				this.Move.started -= instance.OnMove;
				this.Move.performed -= instance.OnMove;
				this.Move.canceled -= instance.OnMove;
				this.Look.started -= instance.OnLook;
				this.Look.performed -= instance.OnLook;
				this.Look.canceled -= instance.OnLook;
				this.Fire.started -= instance.OnFire;
				this.Fire.performed -= instance.OnFire;
				this.Fire.canceled -= instance.OnFire;
			}

			// Token: 0x060011FE RID: 4606 RVA: 0x000724D5 File Offset: 0x000706D5
			public void RemoveCallbacks(CustomUiInput.IPlayerActions instance)
			{
				if (this.m_Wrapper.m_PlayerActionsCallbackInterfaces.Remove(instance))
				{
					this.UnregisterCallbacks(instance);
				}
			}

			// Token: 0x060011FF RID: 4607 RVA: 0x000724F4 File Offset: 0x000706F4
			public void SetCallbacks(CustomUiInput.IPlayerActions instance)
			{
				foreach (CustomUiInput.IPlayerActions instance2 in this.m_Wrapper.m_PlayerActionsCallbackInterfaces)
				{
					this.UnregisterCallbacks(instance2);
				}
				this.m_Wrapper.m_PlayerActionsCallbackInterfaces.Clear();
				this.AddCallbacks(instance);
			}

			// Token: 0x04001064 RID: 4196
			private CustomUiInput m_Wrapper;
		}

		// Token: 0x020001CA RID: 458
		public struct UIActions
		{
			// Token: 0x06001200 RID: 4608 RVA: 0x00072564 File Offset: 0x00070764
			public UIActions(CustomUiInput wrapper)
			{
				this.m_Wrapper = wrapper;
			}

			// Token: 0x17000116 RID: 278
			// (get) Token: 0x06001201 RID: 4609 RVA: 0x0007256D File Offset: 0x0007076D
			public InputAction Navigate
			{
				get
				{
					return this.m_Wrapper.m_UI_Navigate;
				}
			}

			// Token: 0x17000117 RID: 279
			// (get) Token: 0x06001202 RID: 4610 RVA: 0x0007257A File Offset: 0x0007077A
			public InputAction Submit
			{
				get
				{
					return this.m_Wrapper.m_UI_Submit;
				}
			}

			// Token: 0x17000118 RID: 280
			// (get) Token: 0x06001203 RID: 4611 RVA: 0x00072587 File Offset: 0x00070787
			public InputAction Cancel
			{
				get
				{
					return this.m_Wrapper.m_UI_Cancel;
				}
			}

			// Token: 0x17000119 RID: 281
			// (get) Token: 0x06001204 RID: 4612 RVA: 0x00072594 File Offset: 0x00070794
			public InputAction Point
			{
				get
				{
					return this.m_Wrapper.m_UI_Point;
				}
			}

			// Token: 0x1700011A RID: 282
			// (get) Token: 0x06001205 RID: 4613 RVA: 0x000725A1 File Offset: 0x000707A1
			public InputAction Click
			{
				get
				{
					return this.m_Wrapper.m_UI_Click;
				}
			}

			// Token: 0x1700011B RID: 283
			// (get) Token: 0x06001206 RID: 4614 RVA: 0x000725AE File Offset: 0x000707AE
			public InputAction ScrollWheel
			{
				get
				{
					return this.m_Wrapper.m_UI_ScrollWheel;
				}
			}

			// Token: 0x1700011C RID: 284
			// (get) Token: 0x06001207 RID: 4615 RVA: 0x000725BB File Offset: 0x000707BB
			public InputAction MiddleClick
			{
				get
				{
					return this.m_Wrapper.m_UI_MiddleClick;
				}
			}

			// Token: 0x1700011D RID: 285
			// (get) Token: 0x06001208 RID: 4616 RVA: 0x000725C8 File Offset: 0x000707C8
			public InputAction RightClick
			{
				get
				{
					return this.m_Wrapper.m_UI_RightClick;
				}
			}

			// Token: 0x1700011E RID: 286
			// (get) Token: 0x06001209 RID: 4617 RVA: 0x000725D5 File Offset: 0x000707D5
			public InputAction TrackedDevicePosition
			{
				get
				{
					return this.m_Wrapper.m_UI_TrackedDevicePosition;
				}
			}

			// Token: 0x1700011F RID: 287
			// (get) Token: 0x0600120A RID: 4618 RVA: 0x000725E2 File Offset: 0x000707E2
			public InputAction TrackedDeviceOrientation
			{
				get
				{
					return this.m_Wrapper.m_UI_TrackedDeviceOrientation;
				}
			}

			// Token: 0x0600120B RID: 4619 RVA: 0x000725EF File Offset: 0x000707EF
			public InputActionMap Get()
			{
				return this.m_Wrapper.m_UI;
			}

			// Token: 0x0600120C RID: 4620 RVA: 0x000725FC File Offset: 0x000707FC
			public void Enable()
			{
				this.Get().Enable();
			}

			// Token: 0x0600120D RID: 4621 RVA: 0x00072609 File Offset: 0x00070809
			public void Disable()
			{
				this.Get().Disable();
			}

			// Token: 0x17000120 RID: 288
			// (get) Token: 0x0600120E RID: 4622 RVA: 0x00072616 File Offset: 0x00070816
			public bool enabled
			{
				get
				{
					return this.Get().enabled;
				}
			}

			// Token: 0x0600120F RID: 4623 RVA: 0x00072623 File Offset: 0x00070823
			public static implicit operator InputActionMap(CustomUiInput.UIActions set)
			{
				return set.Get();
			}

			// Token: 0x06001210 RID: 4624 RVA: 0x0007262C File Offset: 0x0007082C
			public void AddCallbacks(CustomUiInput.IUIActions instance)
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

			// Token: 0x06001211 RID: 4625 RVA: 0x00072934 File Offset: 0x00070B34
			private void UnregisterCallbacks(CustomUiInput.IUIActions instance)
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

			// Token: 0x06001212 RID: 4626 RVA: 0x00072C11 File Offset: 0x00070E11
			public void RemoveCallbacks(CustomUiInput.IUIActions instance)
			{
				if (this.m_Wrapper.m_UIActionsCallbackInterfaces.Remove(instance))
				{
					this.UnregisterCallbacks(instance);
				}
			}

			// Token: 0x06001213 RID: 4627 RVA: 0x00072C30 File Offset: 0x00070E30
			public void SetCallbacks(CustomUiInput.IUIActions instance)
			{
				foreach (CustomUiInput.IUIActions instance2 in this.m_Wrapper.m_UIActionsCallbackInterfaces)
				{
					this.UnregisterCallbacks(instance2);
				}
				this.m_Wrapper.m_UIActionsCallbackInterfaces.Clear();
				this.AddCallbacks(instance);
			}

			// Token: 0x04001065 RID: 4197
			private CustomUiInput m_Wrapper;
		}

		// Token: 0x020001CB RID: 459
		public interface IPlayerActions
		{
			// Token: 0x06001214 RID: 4628
			void OnMove(InputAction.CallbackContext context);

			// Token: 0x06001215 RID: 4629
			void OnLook(InputAction.CallbackContext context);

			// Token: 0x06001216 RID: 4630
			void OnFire(InputAction.CallbackContext context);
		}

		// Token: 0x020001CC RID: 460
		public interface IUIActions
		{
			// Token: 0x06001217 RID: 4631
			void OnNavigate(InputAction.CallbackContext context);

			// Token: 0x06001218 RID: 4632
			void OnSubmit(InputAction.CallbackContext context);

			// Token: 0x06001219 RID: 4633
			void OnCancel(InputAction.CallbackContext context);

			// Token: 0x0600121A RID: 4634
			void OnPoint(InputAction.CallbackContext context);

			// Token: 0x0600121B RID: 4635
			void OnClick(InputAction.CallbackContext context);

			// Token: 0x0600121C RID: 4636
			void OnScrollWheel(InputAction.CallbackContext context);

			// Token: 0x0600121D RID: 4637
			void OnMiddleClick(InputAction.CallbackContext context);

			// Token: 0x0600121E RID: 4638
			void OnRightClick(InputAction.CallbackContext context);

			// Token: 0x0600121F RID: 4639
			void OnTrackedDevicePosition(InputAction.CallbackContext context);

			// Token: 0x06001220 RID: 4640
			void OnTrackedDeviceOrientation(InputAction.CallbackContext context);
		}
	}
}
