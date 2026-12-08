using System.Text.RegularExpressions;
using CrystalNyaCore.Extensions;

namespace PCL;

public class ValidateHttp: ValidateBase
{
	public override string Validate(string Str)
	{
		if (StringExtensions.EndsWithF(Str, "/", false))
		{
			Str = Str.Substring(0, checked(Str.Length - 1));
		}
		if (!StringExtensions.RegexCheck(Str, "^(http[s]?)\\://", RegexOptions.None))
		{
			return "输入的网址无效！";
		}
		return "";
	}
}
