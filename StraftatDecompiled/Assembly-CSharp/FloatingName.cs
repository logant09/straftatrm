using System;
using TMPro;
using UnityEngine;

// Token: 0x0200005F RID: 95
public class FloatingName : MonoBehaviour
{
	// Token: 0x06000435 RID: 1077 RVA: 0x0001DC72 File Offset: 0x0001BE72
	private void Awake()
	{
		if (FloatingName.Instance == null)
		{
			FloatingName.Instance = this;
		}
	}

	// Token: 0x06000436 RID: 1078 RVA: 0x0001DC87 File Offset: 0x0001BE87
	private void Start()
	{
		this.pauseManager = PauseManager.Instance;
	}

	// Token: 0x06000437 RID: 1079 RVA: 0x0001DC94 File Offset: 0x0001BE94
	private void Update()
	{
		if (!this.pauseManager.inMainMenu)
		{
			this.nameToShow = "";
		}
		if (this.nameToShow == "")
		{
			this.display.SetActive(false);
		}
		else
		{
			this.display.SetActive(true);
		}
		this.text.text = this.nameToShow;
		base.transform.position = Input.mousePosition;
	}

	// Token: 0x04000464 RID: 1124
	public string nameToShow;

	// Token: 0x04000465 RID: 1125
	[SerializeField]
	private TextMeshProUGUI text;

	// Token: 0x04000466 RID: 1126
	public static FloatingName Instance;

	// Token: 0x04000467 RID: 1127
	public GameObject display;

	// Token: 0x04000468 RID: 1128
	private PauseManager pauseManager;
}
