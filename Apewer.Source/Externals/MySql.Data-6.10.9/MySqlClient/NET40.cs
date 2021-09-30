#if MYSQL_6_10

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Externals.MySql.Data
{

#if NET40

	internal static class NET40
	{
		public static Type GetTypeInfo(this Type type)
		{
			return type;
		}
	}

#endif

}

#endif
