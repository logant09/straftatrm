using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Token: 0x0200011C RID: 284
public class ReBindUI : MonoBehaviour
{
	// Token: 0x06000D9E RID: 3486 RVA: 0x0005BB73 File Offset: 0x00059D73
	private void Start()
	{
		InputManager.rebindFields.Add(this);
	}

	// Token: 0x06000D9F RID: 3487 RVA: 0x0005BB80 File Offset: 0x00059D80
	public void OnEnable()
	{
		this.rebindButton.onClick.AddListener(delegate()
		{
			this.DoRebind();
		});
		this.resetButton.onClick.AddListener(delegate()
		{
			this.ResetBinding();
		});
		if (this.inputActionReference != null)
		{
			InputManager.LoadBindingOverride(this.actionName);
			this.GetBindingInfo();
			this.UpdateUI();
		}
		InputManager.rebindComplete += this.UpdateUI;
		InputManager.rebindCanceled += this.UpdateUI;
	}

	// Token: 0x06000DA0 RID: 3488 RVA: 0x0005BC0C File Offset: 0x00059E0C
	public void Restart()
	{
		if (this.inputActionReference != null)
		{
			InputManager.LoadBindingOverride(this.actionName);
			this.GetBindingInfo();
			this.UpdateUI();
		}
	}

	// Token: 0x06000DA1 RID: 3489 RVA: 0x0005BC33 File Offset: 0x00059E33
	private void OnDisable()
	{
		InputManager.rebindComplete -= this.UpdateUI;
		InputManager.rebindCanceled -= this.UpdateUI;
	}

	// Token: 0x06000DA2 RID: 3490 RVA: 0x0005BC57 File Offset: 0x00059E57
	private void OnValidate()
	{
		if (this.inputActionReference == null)
		{
			return;
		}
		this.GetBindingInfo();
		this.UpdateUI();
	}

	// Token: 0x06000DA3 RID: 3491 RVA: 0x0005BC74 File Offset: 0x00059E74
	private void GetBindingInfo()
	{
		if (this.inputActionReference.action != null)
		{
			this.actionName = this.inputActionReference.action.name;
		}
		if (this.inputActionReference.action.bindings.Count > this.selectedBinding)
		{
			this.inputBinding = this.inputActionReference.action.bindings[this.selectedBinding];
			this.bindingIndex = this.selectedBinding;
		}
	}

	// Token: 0x06000DA4 RID: 3492 RVA: 0x0005BCF4 File Offset: 0x00059EF4
	private void UpdateUI()
	{
		if (PauseManager.Instance != null)
		{
			PauseManager.Instance.sequenceDisplayGameObject.SetActive(false);
		}
		if (this.actionText != null)
		{
			this.actionText.text = this.actionName;
		}
		if (this.rebindText != null)
		{
			if (Application.isPlaying)
			{
				this.rebindText.text = InputManager.GetBindingName(this.actionName, this.bindingIndex);
				return;
			}
			this.rebindText.text = this.inputActionReference.action.GetBindingDisplayString(this.bindingIndex, (InputBinding.DisplayStringOptions)0);
		}
	}

	// Token: 0x06000DA5 RID: 3493 RVA: 0x0005BD91 File Offset: 0x00059F91
	private void DoRebind()
	{
		InputManager.StartRebind(this.actionName, this.bindingIndex, this.rebindText, this.excludeMouse, this.sequenceDisplay);
	}

	// Token: 0x06000DA6 RID: 3494 RVA: 0x0005BDB6 File Offset: 0x00059FB6
	public void ResetBinding()
	{
		InputManager.ResetBinding(this.actionName, this.bindingIndex);
		this.UpdateUI();
	}

	// Token: 0x04000BA5 RID: 2981
	[SerializeField]
	private InputActionReference inputActionReference;

	// Token: 0x04000BA6 RID: 2982
	[SerializeField]
	private bool excludeMouse = true;

	// Token: 0x04000BA7 RID: 2983
	[SerializeField]
	private bool sequenceDisplay;

	// Token: 0x04000BA8 RID: 2984
	[Range(0f, 30f)]
	[SerializeField]
	private int selectedBinding;

	// Token: 0x04000BA9 RID: 2985
	[SerializeField]
	private InputBinding.DisplayStringOptions displayStringOptions;

	// Token: 0x04000BAA RID: 2986
	[Header("Binding info - DO NOT EDIT")]
	[SerializeField]
	private InputBinding inputBinding;

	// Token: 0x04000BAB RID: 2987
	private int bindingIndex;

	// Token: 0x04000BAC RID: 2988
	[HideInInspector]
	public string actionName;

	// Token: 0x04000BAD RID: 2989
	[Header("UI Fields")]
	[SerializeField]
	private TextMeshProUGUI actionText;

	// Token: 0x04000BAE RID: 2990
	[SerializeField]
	private Button rebindButton;

	// Token: 0x04000BAF RID: 2991
	[SerializeField]
	private TextMeshProUGUI rebindText;

	// Token: 0x04000BB0 RID: 2992
	[SerializeField]
	private Button resetButton;
}
