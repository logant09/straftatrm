using System;
using System.Collections;
using System.Collections.Generic;
using HeathenEngineering.DEMO;
using Newtonsoft.Json.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x0200000F RID: 15
public class TimerManager : MonoBehaviour, ISaveable
{
	// Token: 0x0600005F RID: 95 RVA: 0x00003D80 File Offset: 0x00001F80
	private void Start()
	{
		this.timeUI = base.transform.GetChild(0).GetComponent<TextMeshProUGUI>();
		this.timeUIPrevAndPB = base.transform.GetChild(1).GetComponent<TextMeshProUGUI>();
		this.courseName = base.transform.GetChild(2).GetComponent<TextMeshProUGUI>();
		this.courseName.text = "";
		this.timeUI.text = TimerManager.FormatTime(this.time);
		this.beep = base.transform.GetChild(3).GetComponent<AudioSource>();
		this.checkpointSound = base.transform.GetChild(4).GetComponent<AudioSource>();
		this.pbSound = base.transform.GetChild(5).GetComponent<AudioSource>();
		this.canvas = base.GetComponent<Canvas>();
		this.canvas.enabled = false;
		this.triggers = UnityEngine.Object.FindObjectsOfType<TimerTrigger>();
		base.transform.localScale = Vector3.one;
		SaveLoadSystem.Instance.Load();
		this.CheckEnabled();
	}

	// Token: 0x06000060 RID: 96 RVA: 0x00003E80 File Offset: 0x00002080
	public void Enable(bool f)
	{
		this.enabled = f;
		this.CheckEnabled();
	}

	// Token: 0x06000061 RID: 97 RVA: 0x00003E90 File Offset: 0x00002090
	private void CheckEnabled()
	{
		if (this.enabled)
		{
			using (IEnumerator enumerator = this.triggers.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					((TimerTrigger)obj).transform.gameObject.SetActive(true);
				}
				return;
			}
		}
		foreach (object obj2 in this.triggers)
		{
			((TimerTrigger)obj2).transform.gameObject.SetActive(false);
		}
	}

	// Token: 0x06000062 RID: 98 RVA: 0x00003F4C File Offset: 0x0000214C
	private void Update()
	{
		if (this.currentStartPoint != null && Input.GetKey(KeyCode.LeftControl) && Input.GetKeyDown(KeyCode.R))
		{
			this.player.Teleport(this.currentStartPoint.position, this.currentStartPoint.eulerAngles.y, false, this.currentStartPoint, 0f, 0f, false);
		}
		if (!this.timerStarted)
		{
			return;
		}
		this.timeUI.text = TimerManager.FormatTime(this.time);
		this.time += Time.deltaTime;
	}

	// Token: 0x06000063 RID: 99 RVA: 0x00003FE8 File Offset: 0x000021E8
	public void TStart(string course)
	{
		base.CancelInvoke("HideCanvas");
		this.canvas.enabled = true;
		foreach (object obj in this.triggers)
		{
			TimerTrigger timerTrigger = (TimerTrigger)obj;
			if (timerTrigger.transform.parent.gameObject.name == course)
			{
				timerTrigger.ResetMat();
			}
			else
			{
				timerTrigger.HideMat();
			}
		}
		if (course != this.previousCourse)
		{
			this.previousTime = -1f;
			this.previousCourse = course;
		}
		this.prevCheckpoint = 0;
		this.canFinish = false;
		this.mapAndCourse = SceneManager.GetActiveScene().name + "_" + course;
		base.StartCoroutine(this.BeepTimer(1));
		this.courseName.text = "\"" + course + "\"";
		this.time = 0f;
		this.timerStarted = true;
		this.UpdatePrevAndPB();
	}

	// Token: 0x06000064 RID: 100 RVA: 0x0000410C File Offset: 0x0000230C
	public void TCheckpoint(object[] info)
	{
		if (!this.timerStarted)
		{
			return;
		}
		string course = (string)info[0];
		int num = (int)info[1];
		int num2 = (int)info[2];
		if (num != this.prevCheckpoint + 1)
		{
			return;
		}
		foreach (object obj in this.triggers)
		{
			((TimerTrigger)obj).SetMatActive(course, num + 1);
		}
		this.prevCheckpoint = num;
		this.canFinish = (num == num2);
		this.checkpointSound.Play();
		Debug.Log("Checkpoint" + num.ToString() + "/" + num2.ToString());
	}

	// Token: 0x06000065 RID: 101 RVA: 0x000041D8 File Offset: 0x000023D8
	public void TEnd()
	{
		if (!this.canFinish)
		{
			return;
		}
		if (!this.timerStarted)
		{
			return;
		}
		this.timerStarted = false;
		this.LogTime();
		bool flag = this.previousTime > 0f && this.time < this.previousTime;
		if (flag)
		{
			this.pbSound.Play();
		}
		this.previousTime = this.time;
		this.UpdatePrevAndPB();
		SaveLoadSystem.Instance.Save();
		foreach (object obj in this.triggers)
		{
			((TimerTrigger)obj).HideMat();
		}
		base.Invoke("HideCanvas", 5f);
		base.StartCoroutine(this.BlinkTimer());
		base.StartCoroutine(this.BeepTimer(4));
		string a;
		if (flag)
		{
			a = " set a PB on " + this.courseName.text + " with a time of " + TimerManager.FormatTime(this.time);
		}
		else
		{
			a = " completed " + this.courseName.text + " with a time of " + TimerManager.FormatTime(this.time);
		}
		this.AnnounceFinish(a);
	}

	// Token: 0x06000066 RID: 102 RVA: 0x00004320 File Offset: 0x00002520
	private void AnnounceFinish(string a)
	{
		GameObject.Find("LobbyController").GetComponent<LobbyChatUILogic>().SendChatMessage(a);
	}

	// Token: 0x06000067 RID: 103 RVA: 0x00004338 File Offset: 0x00002538
	private void UpdatePrevAndPB()
	{
		float num = -1f;
		if (this.courseTimes.ContainsKey(this.mapAndCourse))
		{
			num = this.courseTimes[this.mapAndCourse];
		}
		if (num < 0f)
		{
			this.timeUIPrevAndPB.text = "\nPersonal Best: -";
		}
		else
		{
			this.timeUIPrevAndPB.text = "\nPersonal Best: " + TimerManager.FormatTime(num);
		}
		if (this.previousTime < 0f)
		{
			TextMeshProUGUI textMeshProUGUI = this.timeUIPrevAndPB;
			textMeshProUGUI.text += "\nPrevious Time: -";
			return;
		}
		TextMeshProUGUI textMeshProUGUI2 = this.timeUIPrevAndPB;
		textMeshProUGUI2.text = textMeshProUGUI2.text + "\nPrevious Time: " + TimerManager.FormatTime(this.previousTime);
	}

	// Token: 0x06000068 RID: 104 RVA: 0x000043F4 File Offset: 0x000025F4
	public void LogTime()
	{
		if (!this.courseTimes.ContainsKey(this.mapAndCourse))
		{
			this.courseTimes.Add(this.mapAndCourse, 0f);
		}
		if (this.time < this.courseTimes[this.mapAndCourse] || Mathf.Approximately(this.courseTimes[this.mapAndCourse], 0f))
		{
			this.courseTimes[this.mapAndCourse] = this.time;
		}
		Debug.Log("Course Times:");
		foreach (KeyValuePair<string, float> keyValuePair in this.courseTimes)
		{
			Debug.Log(string.Format("Key: {0}, Value: {1}", keyValuePair.Key, keyValuePair.Value));
		}
	}

	// Token: 0x06000069 RID: 105 RVA: 0x000044E4 File Offset: 0x000026E4
	public void TShowUI(string course)
	{
		this.mapAndCourse = SceneManager.GetActiveScene().name + "_" + course;
		base.CancelInvoke("HideCanvas");
		this.canvas.enabled = true;
		if (course != this.previousCourse)
		{
			this.previousTime = -1f;
			this.previousCourse = course;
		}
		foreach (object obj in this.triggers)
		{
			TimerTrigger timerTrigger = (TimerTrigger)obj;
			if (timerTrigger.transform.parent.gameObject.name == course)
			{
				timerTrigger.ResetMat();
			}
			else
			{
				timerTrigger.HideMat();
			}
		}
		this.courseName.text = "\"" + course + "\"";
		this.timeUI.text = TimerManager.FormatTime(0f);
		this.UpdatePrevAndPB();
	}

	// Token: 0x0600006A RID: 106 RVA: 0x000045EC File Offset: 0x000027EC
	public void THideUI(string course)
	{
		if (this.timerStarted)
		{
			return;
		}
		foreach (object obj in this.triggers)
		{
			((TimerTrigger)obj).HideMat();
		}
		base.CancelInvoke("HideCanvas");
		this.canvas.enabled = false;
	}

	// Token: 0x0600006B RID: 107 RVA: 0x00004664 File Offset: 0x00002864
	private IEnumerator BlinkTimer()
	{
		int num;
		for (int i = 0; i < 5; i = num + 1)
		{
			this.timeUI.gameObject.SetActive(false);
			yield return new WaitForSeconds(0.2f);
			this.timeUI.gameObject.SetActive(true);
			yield return new WaitForSeconds(0.35f);
			num = i;
		}
		yield break;
	}

	// Token: 0x0600006C RID: 108 RVA: 0x00004673 File Offset: 0x00002873
	private IEnumerator BeepTimer(int nb)
	{
		int num;
		for (int i = 0; i < nb; i = num + 1)
		{
			this.beep.Play();
			yield return new WaitForSeconds(0.1f);
			num = i;
		}
		yield break;
	}

	// Token: 0x0600006D RID: 109 RVA: 0x00004689 File Offset: 0x00002889
	private void HideCanvas()
	{
		this.canvas.enabled = false;
	}

	// Token: 0x0600006E RID: 110 RVA: 0x00004698 File Offset: 0x00002898
	public static string FormatTime(float totalSeconds)
	{
		int num = Mathf.FloorToInt(totalSeconds / 60f);
		int num2 = Mathf.FloorToInt(totalSeconds % 60f);
		int num3 = Mathf.FloorToInt(totalSeconds * 1000f % 1000f);
		return string.Format("{0:00}:{1:00}:{2:000}", num, num2, num3);
	}

	// Token: 0x0600006F RID: 111 RVA: 0x000046F0 File Offset: 0x000028F0
	public object SaveState()
	{
		return new TimerManager.SaveData
		{
			courseTimes = this.courseTimes
		};
	}

	// Token: 0x06000070 RID: 112 RVA: 0x00004718 File Offset: 0x00002918
	public void LoadState(JContainer state)
	{
		TimerManager.SaveData saveData = state.ToObject<TimerManager.SaveData>();
		this.courseTimes = saveData.courseTimes;
	}

	// Token: 0x04000067 RID: 103
	public new bool enabled = true;

	// Token: 0x04000068 RID: 104
	public Material invisibleMat;

	// Token: 0x04000069 RID: 105
	private TextMeshProUGUI timeUI;

	// Token: 0x0400006A RID: 106
	private TextMeshProUGUI timeUIPrevAndPB;

	// Token: 0x0400006B RID: 107
	private TextMeshProUGUI courseName;

	// Token: 0x0400006C RID: 108
	private AudioSource beep;

	// Token: 0x0400006D RID: 109
	private AudioSource checkpointSound;

	// Token: 0x0400006E RID: 110
	private AudioSource pbSound;

	// Token: 0x0400006F RID: 111
	private Canvas canvas;

	// Token: 0x04000070 RID: 112
	private Array triggers;

	// Token: 0x04000071 RID: 113
	[HideInInspector]
	public FirstPersonController player;

	// Token: 0x04000072 RID: 114
	[HideInInspector]
	public Transform currentStartPoint;

	// Token: 0x04000073 RID: 115
	private float time;

	// Token: 0x04000074 RID: 116
	private float previousTime = -1f;

	// Token: 0x04000075 RID: 117
	private string previousCourse = "";

	// Token: 0x04000076 RID: 118
	private string mapAndCourse = "";

	// Token: 0x04000077 RID: 119
	public bool timerStarted;

	// Token: 0x04000078 RID: 120
	private Dictionary<string, float> courseTimes = new Dictionary<string, float>();

	// Token: 0x04000079 RID: 121
	private bool canFinish;

	// Token: 0x0400007A RID: 122
	private int prevCheckpoint;

	// Token: 0x02000010 RID: 16
	[Serializable]
	private struct SaveData
	{
		// Token: 0x0400007B RID: 123
		public Dictionary<string, float> courseTimes;
	}
}
