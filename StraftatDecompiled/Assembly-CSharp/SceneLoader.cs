using System;
using System.Collections;
using System.Runtime.CompilerServices;
using FishNet;
using FishNet.Managing.Scened;
using FishNet.Object;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x02000123 RID: 291
public class SceneLoader : MonoBehaviour
{
	// Token: 0x06000DD9 RID: 3545 RVA: 0x0005D732 File Offset: 0x0005B932
	private void Awake()
	{
		if (SceneLoader.Instance == null)
		{
			SceneLoader.Instance = this;
		}
	}

	// Token: 0x06000DDA RID: 3546 RVA: 0x0005D747 File Offset: 0x0005B947
	private void Start()
	{
		this.Shuffle(this.SCENE_NAME);
	}

	// Token: 0x06000DDB RID: 3547 RVA: 0x0005D758 File Offset: 0x0005B958
	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.V))
		{
			this.LoadScene();
		}
		this.currentScene = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
	}

	// Token: 0x06000DDC RID: 3548 RVA: 0x0005D787 File Offset: 0x0005B987
	public void LoadScene()
	{
		if (this.canSwitch)
		{
			this.LoadSceneInternal();
		}
	}

	// Token: 0x06000DDD RID: 3549 RVA: 0x0005D798 File Offset: 0x0005B998
	public void LoadSceneInternal()
	{
		base.StartCoroutine(this.CanStartAgain());
		GameObject.FindGameObjectsWithTag("ClientInstance");
		SceneLoadData sceneLoadData = new SceneLoadData(this.SCENE_NAME[this.sceneIndex]);
		sceneLoadData.ReplaceScenes = ReplaceOption.All;
		InstanceFinder.SceneManager.LoadGlobalScenes(sceneLoadData);
		if (this.sceneIndex < this.SCENE_NAME.Length - 1)
		{
			this.sceneIndex++;
			return;
		}
		this.sceneIndex = 0;
	}

	// Token: 0x06000DDE RID: 3550 RVA: 0x0005D80A File Offset: 0x0005BA0A
	private IEnumerator CanStartAgain()
	{
		this.canSwitch = false;
		yield return new WaitForSeconds(0.5f);
		this.canSwitch = true;
		yield break;
	}

	// Token: 0x06000DDF RID: 3551 RVA: 0x0005D81C File Offset: 0x0005BA1C
	public void LoadSceneSteam()
	{
		GameObject[] array = GameObject.FindGameObjectsWithTag("ClientInstance");
		SceneLoadData sceneLoadData = new SceneLoadData(this.SCENE_NAME[this.sceneIndex]);
		sceneLoadData.MovedNetworkObjects = new NetworkObject[array.Length];
		LoadOptions options = new LoadOptions
		{
			AllowStacking = true
		};
		sceneLoadData.Options = options;
		for (int i = 0; i < array.Length; i++)
		{
			sceneLoadData.MovedNetworkObjects[i] = array[i].GetComponent<NetworkObject>();
		}
		sceneLoadData.ReplaceScenes = ReplaceOption.All;
		InstanceFinder.SceneManager.LoadConnectionScenes(sceneLoadData);
	}

	// Token: 0x06000DE0 RID: 3552 RVA: 0x0005D89C File Offset: 0x0005BA9C
	public void LoadSceneFromMenu()
	{
		SceneLoadData sceneLoadData = new SceneLoadData(this.SCENE_NAME[this.sceneIndex]);
		sceneLoadData.ReplaceScenes = ReplaceOption.All;
		InstanceFinder.SceneManager.LoadGlobalScenes(sceneLoadData);
		if (this.sceneIndex < this.SCENE_NAME.Length - 1)
		{
			this.sceneIndex++;
			return;
		}
		this.sceneIndex = 0;
	}

	// Token: 0x06000DE1 RID: 3553 RVA: 0x0005D8F6 File Offset: 0x0005BAF6
	public void ReturnToMenu()
	{
		UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
	}

	// Token: 0x06000DE2 RID: 3554 RVA: 0x0005D904 File Offset: 0x0005BB04
	public void Shuffle(string[] texts)
	{
		for (int i = 0; i < texts.Length; i++)
		{
			string text = texts[i];
			int num = UnityEngine.Random.Range(i, texts.Length);
			texts[i] = texts[num];
			texts[num] = text;
		}
	}

	// Token: 0x06000DE3 RID: 3555 RVA: 0x0005D938 File Offset: 0x0005BB38
	public void LoadScene(string sceneName)
	{
		SceneLoader.<LoadScene>d__20 <LoadScene>d__;
		<LoadScene>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
		<LoadScene>d__.<>4__this = this;
		<LoadScene>d__.sceneName = sceneName;
		<LoadScene>d__.<>1__state = -1;
		<LoadScene>d__.<>t__builder.Start<SceneLoader.<LoadScene>d__20>(ref <LoadScene>d__);
	}

	// Token: 0x04000BE5 RID: 3045
	public string[] SCENE_NAME;

	// Token: 0x04000BE6 RID: 3046
	public int sceneIndex;

	// Token: 0x04000BE7 RID: 3047
	private float respawnTimer;

	// Token: 0x04000BE8 RID: 3048
	public string currentScene;

	// Token: 0x04000BE9 RID: 3049
	private float timer;

	// Token: 0x04000BEA RID: 3050
	public bool canSwitch = true;

	// Token: 0x04000BEB RID: 3051
	public PlayerTracker manager;

	// Token: 0x04000BEC RID: 3052
	[SerializeField]
	public GameObject _loaderCanvas;

	// Token: 0x04000BED RID: 3053
	[SerializeField]
	public TextMeshProUGUI sceneText;

	// Token: 0x04000BEE RID: 3054
	public static SceneLoader Instance;
}
