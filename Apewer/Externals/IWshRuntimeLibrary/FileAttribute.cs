#if NETFX

using System;

namespace IWshRuntimeLibrary
{
	// Token: 0x02000012 RID: 18
	internal enum FileAttribute
	{
		// Token: 0x04000017 RID: 23
		Normal,
		// Token: 0x04000018 RID: 24
		ReadOnly,
		// Token: 0x04000019 RID: 25
		Hidden,
		// Token: 0x0400001A RID: 26
		System = 4,
		// Token: 0x0400001B RID: 27
		Volume = 8,
		// Token: 0x0400001C RID: 28
		Directory = 16,
		// Token: 0x0400001D RID: 29
		Archive = 32,
		// Token: 0x0400001E RID: 30
		Alias = 1024,
		// Token: 0x0400001F RID: 31
		Compressed = 2048
	}
}

#endif
