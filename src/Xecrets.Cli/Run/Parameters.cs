#region Copyright and GPL License

/*
 * Xecrets Cli - Copyright © 2022-2025 Svante Seleborg, All Rights Reserved.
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
using Xecrets.Cli.Implementation;
using Xecrets.Cli.Log;
using Xecrets.Cli.Public;

namespace Xecrets.Cli.Run;

internal class Parameters(OptionsParser parser, CliServices cliServices) : IDisposable
{
    public bool IsDryRun { get; private set; } = true;

    public bool IsStdoutLog { get; set; }

    public bool Overwrite { get; set; }

    public bool Compress { get; set; } = true;

    public bool AsciiArmor { get; set; }

    public Dictionary<FileCategory, long> InMemory { get; } = [];

    /// <summary>
    /// The code page of the ANSI encoding unless --code-page sets another, since the command line tool runs with
    /// invariant globalization and cannot tell the one of the culture of the caller.
    /// </summary>
    public static Encoding DefaultAnsiEncoding { get; } = Encoding.GetEncoding(1252);

    /// <summary>
    /// The encoding of text without a byte order mark that is not UTF-8, in <see cref="DefaultAnsiCodePage"/> until it
    /// is set.
    /// </summary>
    public Encoding AnsiEncoding
    {
        get => field ??= DefaultAnsiEncoding;
        set;
    }

    /// <summary>
    /// Set in the dry run when an operation, or logging with --stdout, writes to standard output, so only one may.
    /// </summary>
    public bool StdoutClaimed { get; set; }

    public string CrashLogFile { get; set; } = string.Empty;

    public CultureInfo Culture { get; set; } = CultureInfo.InvariantCulture;

    public TotalsTracker TotalsTracker { get; } = new TotalsTracker(cliServices);

    public ILogger Logger => TotalsTracker.Logger;

    public IProgressContext Progress => Logger.TotalsProgress;

    public ParsedOp CurrentOp { get; set; } = new ParsedOp(XfOpCode.None);

    public IList<string> Arguments => CurrentOp.Arguments;

    public XfOpCode OpCode => CurrentOp.OpCode;

    public bool Flag => CurrentOp.Flag;

    public string Arg1 => CurrentOp.Arg1;

    public string Arg2 => CurrentOp.Arg2;

    public string Arg3 => CurrentOp.Arg3;

    public IList<PublicKey> LoadedPublicKeys { get; } = [];

    public EncryptedWithParameters EncryptedWithParameters { get; set; } = EncryptedWithParameters.Empty;

    public OptionsParser Parser { get; } = parser;

    public CliServices CliServices { get; } = cliServices;

    public ICoreServices CoreServices => CliServices.CoreServices;

    public IDesktopServices DesktopServices => CliServices.DesktopServices;

    public IList<Identity> Identities { get; } = [];

    public IList<string> SharingEmails { get; } = [];

    public IDictionary<string, object> JwtClaims { get; } = new Dictionary<string, object>();

    public string JwtIssuer { get; set; } = string.Empty;

    public string JwtAudience { get; set; } = string.Empty;

    public string JwtPrivateKeyPem { get; set; } = string.Empty;

    public int JwtDaysUntilExpiration { get; set; }

    public Slip39Parameters Slip39 { get; set; } = new();

    public IEnumerable<PublicKey> PublicKeys
    {
        get
        {
            return Identities.SelectMany(i => i.KeyPairs.Select(k => k.PublicKey)).Concat(LoadedPublicKeys);
        }
    }

    public int HelpLevel { get; set; }

    public bool ProgrammaticUse { get; set; }

    public void StartReal()
    {
        IsDryRun = false;
    }

    public void Dispose()
    {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!disposing)
        {
        }
    }
}
