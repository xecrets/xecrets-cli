#region Copyright and GPL License

/*
 * Xecrets Cli - Copyright © 2022-2026 Svante Seleborg, All Rights Reserved.
 *
 * This code file is part of Xecrets Cli, parts of which in turn are derived from AxCrypt as licensed under GPL v3 or later.
 *
 * However, this code is not derived from AxCrypt and is separately copyrighted and only licensed as follows unless
 * explicitly licensed otherwise. If you use any part of this code in your software, please see https://www.gnu.org/licenses/
 * for details of what this means for you.
 *
 * Xecrets Cli is free software: you can redistribute it and/or modify it under the terms of the GNU General Public License
 * as published by the Free Software Foundation, either version 3 of the License, or (at your option) any later version.
 *
 * Xecrets Cli is distributed in the hope that it will be useful, but WITHOUT ANY WARRANTY; without even the implied
 * warranty of MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the GNU General Public License for more details.
 *
 * You should have received a copy of the GNU General Public License along with Xecrets Cli.  If not, see <https://www.gnu.org/licenses/>.
 *
 * The source repository can be found at https://github.com/ please go there for more information, suggestions and
 * contributions. You may also visit https://www.axantum.com for more information about the author.
*/

#endregion Copyright and GPL License

using System.Globalization;
using System.Text;

using Xecrets.Cli.Abstractions;
using Xecrets.Cli.Public;
using Xecrets.Cli.Run;

namespace Xecrets.Cli.Operation;

/// <summary>
/// Sets the ANSI encoding of text without a byte order mark that is not UTF-8, since the command line tool runs with
/// invariant globalization and cannot tell the one of the culture of the caller.
/// </summary>
internal class CodePageOperation : IExecutionPhases
{
    public Task<Status> DryAsync(Parameters parameters)
    {
        return Task.FromResult(SetAnsiEncoding(parameters));
    }

    public Task<Status> RealAsync(Parameters parameters)
    {
        return Task.FromResult(SetAnsiEncoding(parameters));
    }

    private static Status SetAnsiEncoding(Parameters parameters)
    {
        if (!int.TryParse(parameters.Arg1, NumberStyles.None, CultureInfo.InvariantCulture, out int codePage))
        {
            return InvalidCodePage(parameters);
        }

        try
        {
            parameters.AnsiEncoding = codePage == 0 ? Parameters.DefaultAnsiEncoding : Encoding.GetEncoding(codePage);
        }
        catch (Exception ex) when (ex is NotSupportedException or ArgumentOutOfRangeException)
        {
            // The caller gives a code page that is not known, or not a code page at all.
            return InvalidCodePage(parameters);
        }

        return Status.Success;
    }

    private static Status InvalidCodePage(Parameters parameters) =>
        new(XfStatusCode.InvalidOption, parameters, "'{0}' is not a supported ANSI code page, or 0 for the default.".Format(parameters.Arg1));
}
