using System;
using System.Collections;
using System.Collections.Generic;

namespace FishySteamworks
{
	// Token: 0x020001E3 RID: 483
	public class BidirectionalDictionary<T1, T2> : IEnumerable
	{
		// Token: 0x17000125 RID: 293
		// (get) Token: 0x06001274 RID: 4724 RVA: 0x00074FC7 File Offset: 0x000731C7
		public IEnumerable<T1> FirstTypes
		{
			get
			{
				return this.t1ToT2Dict.Keys;
			}
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x06001275 RID: 4725 RVA: 0x00074FD4 File Offset: 0x000731D4
		public IEnumerable<T2> SecondTypes
		{
			get
			{
				return this.t2ToT1Dict.Keys;
			}
		}

		// Token: 0x06001276 RID: 4726 RVA: 0x00074FE1 File Offset: 0x000731E1
		public IEnumerator GetEnumerator()
		{
			return this.t1ToT2Dict.GetEnumerator();
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x06001277 RID: 4727 RVA: 0x00074FF3 File Offset: 0x000731F3
		public int Count
		{
			get
			{
				return this.t1ToT2Dict.Count;
			}
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x06001278 RID: 4728 RVA: 0x00075000 File Offset: 0x00073200
		public Dictionary<T1, T2> First
		{
			get
			{
				return this.t1ToT2Dict;
			}
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x06001279 RID: 4729 RVA: 0x00075008 File Offset: 0x00073208
		public Dictionary<T2, T1> Second
		{
			get
			{
				return this.t2ToT1Dict;
			}
		}

		// Token: 0x0600127A RID: 4730 RVA: 0x00075010 File Offset: 0x00073210
		public void Add(T1 key, T2 value)
		{
			if (this.t1ToT2Dict.ContainsKey(key))
			{
				this.Remove(key);
			}
			this.t1ToT2Dict[key] = value;
			this.t2ToT1Dict[value] = key;
		}

		// Token: 0x0600127B RID: 4731 RVA: 0x00075041 File Offset: 0x00073241
		public void Add(T2 key, T1 value)
		{
			if (this.t2ToT1Dict.ContainsKey(key))
			{
				this.Remove(key);
			}
			this.t2ToT1Dict[key] = value;
			this.t1ToT2Dict[value] = key;
		}

		// Token: 0x0600127C RID: 4732 RVA: 0x00075072 File Offset: 0x00073272
		public T2 Get(T1 key)
		{
			return this.t1ToT2Dict[key];
		}

		// Token: 0x0600127D RID: 4733 RVA: 0x00075080 File Offset: 0x00073280
		public T1 Get(T2 key)
		{
			return this.t2ToT1Dict[key];
		}

		// Token: 0x0600127E RID: 4734 RVA: 0x0007508E File Offset: 0x0007328E
		public bool TryGetValue(T1 key, out T2 value)
		{
			return this.t1ToT2Dict.TryGetValue(key, out value);
		}

		// Token: 0x0600127F RID: 4735 RVA: 0x0007509D File Offset: 0x0007329D
		public bool TryGetValue(T2 key, out T1 value)
		{
			return this.t2ToT1Dict.TryGetValue(key, out value);
		}

		// Token: 0x06001280 RID: 4736 RVA: 0x000750AC File Offset: 0x000732AC
		public bool Contains(T1 key)
		{
			return this.t1ToT2Dict.ContainsKey(key);
		}

		// Token: 0x06001281 RID: 4737 RVA: 0x000750BA File Offset: 0x000732BA
		public bool Contains(T2 key)
		{
			return this.t2ToT1Dict.ContainsKey(key);
		}

		// Token: 0x06001282 RID: 4738 RVA: 0x000750C8 File Offset: 0x000732C8
		public void Remove(T1 key)
		{
			if (this.Contains(key))
			{
				T2 key2 = this.t1ToT2Dict[key];
				this.t1ToT2Dict.Remove(key);
				this.t2ToT1Dict.Remove(key2);
			}
		}

		// Token: 0x06001283 RID: 4739 RVA: 0x00075108 File Offset: 0x00073308
		public void Remove(T2 key)
		{
			if (this.Contains(key))
			{
				T1 key2 = this.t2ToT1Dict[key];
				this.t1ToT2Dict.Remove(key2);
				this.t2ToT1Dict.Remove(key);
			}
		}

		// Token: 0x1700012A RID: 298
		public T1 this[T2 key]
		{
			get
			{
				return this.t2ToT1Dict[key];
			}
			set
			{
				this.Add(key, value);
			}
		}

		// Token: 0x1700012B RID: 299
		public T2 this[T1 key]
		{
			get
			{
				return this.t1ToT2Dict[key];
			}
			set
			{
				this.Add(key, value);
			}
		}

		// Token: 0x040010B2 RID: 4274
		private Dictionary<T1, T2> t1ToT2Dict = new Dictionary<T1, T2>();

		// Token: 0x040010B3 RID: 4275
		private Dictionary<T2, T1> t2ToT1Dict = new Dictionary<T2, T1>();
	}
}
