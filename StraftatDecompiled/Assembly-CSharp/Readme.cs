using System;
using UnityEngine;

// Token: 0x0200018B RID: 395
public class Readme : ScriptableObject
{
	// Token: 0x04000EE8 RID: 3816
	public Texture2D icon;

	// Token: 0x04000EE9 RID: 3817
	public string title;

	// Token: 0x04000EEA RID: 3818
	public Readme.Section[] sections;

	// Token: 0x04000EEB RID: 3819
	public bool loadedLayout;

	// Token: 0x0200018C RID: 396
	[Serializable]
	public class Section
	{
		// Token: 0x04000EEC RID: 3820
		public string heading;

		// Token: 0x04000EED RID: 3821
		public string text;

		// Token: 0x04000EEE RID: 3822
		public string linkText;

		// Token: 0x04000EEF RID: 3823
		public string url;
	}
}
