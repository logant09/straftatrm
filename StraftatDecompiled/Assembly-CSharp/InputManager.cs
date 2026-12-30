using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

// Token: 0x0200011A RID: 282
public class InputManager : MonoBehaviour
{
	// Token: 0x14000003 RID: 3
	// (add) Token: 0x06000D8B RID: 3467 RVA: 0x0005B520 File Offset: 0x00059720
	// (remove) Token: 0x06000D8C RID: 3468 RVA: 0x0005B554 File Offset: 0x00059754
	public static event Action rebindComplete;

	// Token: 0x14000004 RID: 4
	// (add) Token: 0x06000D8D RID: 3469 RVA: 0x0005B588 File Offset: 0x00059788
	// (remove) Token: 0x06000D8E RID: 3470 RVA: 0x0005B5BC File Offset: 0x000597BC
	public static event Action rebindCanceled;

	// Token: 0x14000005 RID: 5
	// (add) Token: 0x06000D8F RID: 3471 RVA: 0x0005B5F0 File Offset: 0x000597F0
	// (remove) Token: 0x06000D90 RID: 3472 RVA: 0x0005B624 File Offset: 0x00059824
	public static event Action<InputAction, int> rebindStarted;

	// Token: 0x06000D91 RID: 3473 RVA: 0x0005B657 File Offset: 0x00059857
	private void Awake()
	{
		if (InputManager.inputActions == null)
		{
			InputManager.inputActions = new PlayerControls();
		}
	}

	// Token: 0x06000D92 RID: 3474 RVA: 0x0005B66C File Offset: 0x0005986C
	public static void RestartEngine()
	{
		InputManager.inputActions = new PlayerControls();
		foreach (ReBindUI reBindUI in InputManager.rebindFields)
		{
			reBindUI.Restart();
		}
	}

	// Token: 0x06000D93 RID: 3475 RVA: 0x0005B6C8 File Offset: 0x000598C8
	public static void StartRebind(string actionName, int bindingIndex, TextMeshProUGUI statusText, bool excludeMouse, bool sequenceDisplay)
	{
		InputAction inputAction = InputManager.inputActions.asset.FindAction(actionName, false);
		if (inputAction == null || inputAction.bindings.Count <= bindingIndex)
		{
			Debug.Log("Couldnt find action or binding");
			return;
		}
		if (inputAction.bindings[bindingIndex].isComposite)
		{
			int num = bindingIndex + 1;
			if (num < inputAction.bindings.Count && inputAction.bindings[num].isPartOfComposite)
			{
				InputManager.DoRebind(inputAction, num, statusText, true, excludeMouse, sequenceDisplay);
				return;
			}
		}
		else
		{
			InputManager.DoRebind(inputAction, bindingIndex, statusText, false, excludeMouse, sequenceDisplay);
		}
	}

	// Token: 0x06000D94 RID: 3476 RVA: 0x0005B768 File Offset: 0x00059968
	private static void DoRebind(InputAction actionToRebind, int bindingIndex, TextMeshProUGUI statusText, bool allCompositeParts, bool excludeMouse, bool sequenceDisplay)
	{
		if (actionToRebind == null || bindingIndex < 0)
		{
			return;
		}
		if (sequenceDisplay)
		{
			PauseManager.Instance.sequenceDisplayGameObject.SetActive(true);
		}
		statusText.text = "Press a " + actionToRebind.expectedControlType;
		actionToRebind.Disable();
		InputActionRebindingExtensions.RebindingOperation rebindingOperation = actionToRebind.PerformInteractiveRebinding(bindingIndex).WithCancelingThrough("<Keyboard>/escape");
		rebindingOperation.OnComplete(delegate(InputActionRebindingExtensions.RebindingOperation operation)
		{
			actionToRebind.Enable();
			operation.Dispose();
			if (allCompositeParts)
			{
				int num = bindingIndex + 1;
				if (num < actionToRebind.bindings.Count && actionToRebind.bindings[num].isPartOfComposite)
				{
					if (sequenceDisplay)
					{
						PauseManager.Instance.sequenceDisplayGameObject.SetActive(true);
					}
					InputManager.DoRebind(actionToRebind, num, statusText, allCompositeParts, excludeMouse, sequenceDisplay);
				}
			}
			InputManager.SaveBindingOverride(actionToRebind);
			Action action2 = InputManager.rebindComplete;
			if (action2 == null)
			{
				return;
			}
			action2();
		});
		rebindingOperation.OnCancel(delegate(InputActionRebindingExtensions.RebindingOperation operation)
		{
			actionToRebind.Enable();
			operation.Dispose();
			Action action2 = InputManager.rebindCanceled;
			if (action2 == null)
			{
				return;
			}
			action2();
		});
		Action<InputAction, int> action = InputManager.rebindStarted;
		if (action != null)
		{
			action(actionToRebind, bindingIndex);
		}
		rebindingOperation.Start();
	}

	// Token: 0x06000D95 RID: 3477 RVA: 0x0005B85F File Offset: 0x00059A5F
	public static string GetBindingName(string actionName, int bindingIndex)
	{
		if (InputManager.inputActions == null)
		{
			InputManager.inputActions = new PlayerControls();
		}
		return InputManager.inputActions.asset.FindAction(actionName, false).GetBindingDisplayString(bindingIndex, (InputBinding.DisplayStringOptions)0);
	}

	// Token: 0x06000D96 RID: 3478 RVA: 0x0005B88C File Offset: 0x00059A8C
	private static void SaveBindingOverride(InputAction action)
	{
		for (int i = 0; i < action.bindings.Count; i++)
		{
			InputActionMap actionMap = action.actionMap;
			PlayerPrefs.SetString(((actionMap != null) ? actionMap.ToString() : null) + action.name + i.ToString(), action.bindings[i].overridePath);
		}
	}

	// Token: 0x06000D97 RID: 3479 RVA: 0x0005B8F4 File Offset: 0x00059AF4
	public static void LoadBindingOverride(string actionName)
	{
		if (InputManager.inputActions == null)
		{
			InputManager.inputActions = new PlayerControls();
		}
		InputAction inputAction = InputManager.inputActions.asset.FindAction(actionName, false);
		for (int i = 0; i < inputAction.bindings.Count; i++)
		{
			InputActionMap actionMap = inputAction.actionMap;
			if (!string.IsNullOrEmpty(PlayerPrefs.GetString(((actionMap != null) ? actionMap.ToString() : null) + inputAction.name + i.ToString(), inputAction.bindings[i].overridePath)))
			{
				InputAction action = inputAction;
				int bindingIndex = i;
				InputActionMap actionMap2 = inputAction.actionMap;
				action.ApplyBindingOverride(bindingIndex, PlayerPrefs.GetString(((actionMap2 != null) ? actionMap2.ToString() : null) + inputAction.name + i.ToString(), inputAction.bindings[i].overridePath));
			}
		}
	}

	// Token: 0x06000D98 RID: 3480 RVA: 0x0005B9D4 File Offset: 0x00059BD4
	public static void ResetBinding(string actionName, int bindingIndex)
	{
		InputAction inputAction = InputManager.inputActions.asset.FindAction(actionName, false);
		if (inputAction == null || inputAction.bindings.Count <= bindingIndex)
		{
			Debug.Log("Couldnt find action or binding");
			return;
		}
		if (inputAction.bindings[bindingIndex].isComposite)
		{
			for (int i = bindingIndex; i < inputAction.bindings.Count; i++)
			{
				if (!inputAction.bindings[i].isComposite && !inputAction.bindings[i].isPartOfComposite)
				{
					break;
				}
				inputAction.RemoveBindingOverride(i);
			}
		}
		else
		{
			inputAction.RemoveBindingOverride(bindingIndex);
		}
		InputManager.SaveBindingOverride(inputAction);
	}

	// Token: 0x04000B99 RID: 2969
	public static PlayerControls inputActions;

	// Token: 0x04000B9A RID: 2970
	private static int iteration;

	// Token: 0x04000B9E RID: 2974
	public static List<ReBindUI> rebindFields = new List<ReBindUI>();
}
