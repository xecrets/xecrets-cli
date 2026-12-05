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

using System.Text.RegularExpressions;

using Xecrets.Cli.Abstractions;
using Xecrets.Cli.Operation;
using Xecrets.Cli.Public;
using Xecrets.Core.Public;

namespace Xecrets.Cli.Run;

internal abstract partial class RunFactory(Parameters parameters)
{
    const int ErrorSharingViolation = 32;

    readonly Dictionary<XfOpCode, Func<IExecutionPhases>> _operationTable = new()
    {
        { XfOpCode.ArgumentMarkdown, () => new ArgumentMarkdownOperation() },
        { XfOpCode.AsciiArmor, () => new AsciiArmorOperation() },
        { XfOpCode.CliCrashLog, () => new CliCrashLogOperation() },
        { XfOpCode.OptionsCodeExport, () => new OptionsCodeExportOperation() },
        { XfOpCode.SdkCliVersion, () => new SdkCliVersionOperation() },
        { XfOpCode.Begin, () => new BeginOperation() },
        { XfOpCode.CreateKeyPair, () => new CreateKeyPairOperation() },
        { XfOpCode.CliDebugBreak, () => new CliDebugBreakOperation() },
        { XfOpCode.CodePage, () => new CodePageOperation() },
        { XfOpCode.Compress, () => new CompressOperation() },
        { XfOpCode.Crash, () => new CrashOperation() },
        { XfOpCode.DatePattern, () => new DatePatternOperation() },
        { XfOpCode.EncryptLike, () => new EncryptLikeOperation() },
        { XfOpCode.DecryptTo, () => new DecryptToOperation() },
        { XfOpCode.DecryptToFolder, () => new DecryptToFolderOperation() },
        { XfOpCode.Echo, () => new EchoOperation() },
        { XfOpCode.EncryptTo, () => new EncryptToOperation() },
        { XfOpCode.End, () => new EndOperation() },
        { XfOpCode.EnvironmentOption, () => new EnvironmentOptionsOperation() },
        { XfOpCode.ExportPublicKey, () => new ExportPublicKeyOperation() },
        { XfOpCode.OptionsFromFile, () => new FileOptionsOperation() },
        { XfOpCode.GplLicense, () => new GplLicenseOperation() },
        { XfOpCode.Help, () => new HelpOperation() },
        { XfOpCode.InMemory, () => new InMemoryOperation() },
        { XfOpCode.Id, () => new IdOperation() },
        { XfOpCode.SdkJsonLog, () => new SdkJsonLogOperation() },
        { XfOpCode.JwtAudience, () => new JwtAudienceOperation() },
        { XfOpCode.JwtClaims, () => new JwtClaimsOperation() },
        { XfOpCode.JwtCreateKeyPair , () => new JwtCreateKeyPairOperation() },
        { XfOpCode.JwtIssuer, () => new JwtIssuerOperation() },
        { XfOpCode.JwtPrivateKey, () => new JwtUseKeyPairOperation() },
        { XfOpCode.JwtSign, () => new JwtSignOperation() },
        { XfOpCode.JwtVerify, () => new JwtVerifyOperation() },
        { XfOpCode.CliLicense, () => new CliLicenseOperation() },
        { XfOpCode.LoadPrivateKeys, () => new LoadPrivateKeysOperation() },
        { XfOpCode.LoadPublicKeys, () => new LoadPublicKeysOperation() },
        { XfOpCode.NoLog, () => new NoLogOperation() },
        { XfOpCode.None, () => new NoOperation() },
        { XfOpCode.NoAsciiArmor, () => new NoAsciiArmorOperation() },
        { XfOpCode.NoCompress, () => new NoCompressOperation() },
        { XfOpCode.NoOverwrite, () => new NoOverwriteOperation() },
        { XfOpCode.NoProgress, () => new NoProgressOperation() },
        { XfOpCode.Overwrite, () => new OverwriteOperation() },
        { XfOpCode.Password, () => new PasswordOperation() },
        { XfOpCode.CliPlatform, () => new CliPlatformOperation() },
        { XfOpCode.ProgressLog, () => new ProgressLogOperation() },
        { XfOpCode.Slip39Combine, () => new Slip39CombineOperation() },
        { XfOpCode.Slip39Group, () => new Slip39GroupOperation() },
        { XfOpCode.Slip39GroupThreshold, () => new Slip39GroupThresholdOperation() },
        { XfOpCode.Slip39Password, () => new Slip39PasswordOperation() },
        { XfOpCode.Slip39Secret, () => new Slip39SecretOperation() },
        { XfOpCode.Slip39Shares, () => new Slip39SharesOperation() },
        { XfOpCode.Slip39Split, () => new Slip39SplitOperation() },
        { XfOpCode.Slip39Information, () => new Slip39InformationOperation() },
        { XfOpCode.Stdout, () => new StdoutOperation() },
        { XfOpCode.TextLog, () => new TextLogOperation() },
        { XfOpCode.UseKeyPair, () => new UseKeyPairOperation() },
        { XfOpCode.UsePublicKey, () => new UsePublicKeyOperation() },
        { XfOpCode.Wipe, () => new WipeOperation() },
        { XfOpCode.SdkSigInt, () => new SdkSigIntOperation() },
    };

    public Parameters Parameters { get; } = parameters;

    private class SomeAction(RunFactory factory, IExecutionPhases methods, XfOpCode opCode) : IOperation
    {
        public async Task<Status> DoAsync()
        {
            Status status;
            try
            {
                status = factory.Parameters.IsDryRun ? await methods.DryAsync(factory.Parameters) : await methods.RealAsync(factory.Parameters);
            }
            catch (CliException cex)
            {
                status = new Status(cex.Status.StatusCode, cex.ToString());
            }
            catch (XecretsCoreException xcex)
            {
                XfSubStatusCode subStatus = xcex.ErrorCode switch
                {
                    ErrorCode.Success => XfSubStatusCode.Success,
                    ErrorCode.ZeroLengthFile => XfSubStatusCode.ZeroLengthFile,
                    ErrorCode.MagicGuidMissing => XfSubStatusCode.InvalidMagicGuid,
                    ErrorCode.FileFormatError => XfSubStatusCode.FileFormatError,
                    ErrorCode.HmacValidationError => XfSubStatusCode.HmacValidationError,
                    ErrorCode.DataError => XfSubStatusCode.DataError,
                    ErrorCode.CryptographicError => XfSubStatusCode.CryptographicError,
                    ErrorCode.TooNewFileFormatVersion => XfSubStatusCode.TooNewFileFormatVersion,
                    ErrorCode.TooOldFileFormatVersion => XfSubStatusCode.TooOldFileFormatVersion,
                    ErrorCode.UnexpectedEndOfFile => XfSubStatusCode.UnexpectedEndOfFile,
                    ErrorCode.EndOfStream => XfSubStatusCode.EndOfStream,
                    ErrorCode.InvalidBlockLength => XfSubStatusCode.InvalidBlockLength,
                    ErrorCode.UnexpectedHeaderBlockType => XfSubStatusCode.UnexpectedHeaderBlockType,
                    _ => XfSubStatusCode.Unknown,
                };
                status = new Status(XfStatusCode.AxCryptException, subStatus, xcex.Message)
                {
                    Id = factory.Parameters.TotalsTracker.Id,
                    Arg1 = factory.Parameters.Arg1,
                    Arg2 = factory.Parameters.Arg2,
                    Details = xcex.ToString(),
                };
            }
            catch (FileNotFoundException fnfex)
            {
                status = new Status(XfStatusCode.FileUnavailable, fnfex.Message)
                {
                    Id = factory.Parameters.TotalsTracker.Id,
                    Arg1 = fnfex.FileName ?? (factory.Parameters.Arg1),
                    Details = fnfex.ToString(),
                };
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (IOException ioex) when ((ioex.HResult & 0xFFFF) == ErrorSharingViolation)
            {
                Match match = PathInMessageRegex().Match(ioex.Message);
                string path = match.Success ? match.Groups[1].Value : string.Empty;
                string lockedBy = string.Empty;
                if (path.Length > 0)
                {
                    lockedBy = factory.Parameters.CliServices.InUseBy.Path(path);
                }
                string msg = lockedBy.Length > 0 ? $"{ioex.Message} Locked by '{lockedBy}'." : ioex.Message;

                status = new Status(XfStatusCode.LockedInUse, msg)
                {
                    Id = factory.Parameters.TotalsTracker.Id,
                    Arg1 = path.Length > 0 ? path : factory.Parameters.Arg1,
                    Arg2 = factory.Parameters.Arg2,
                    Details = ioex.ToString(),
                };
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                status = new Status(XfStatusCode.FileUnavailable, ex.Message)
                {
                    Id = factory.Parameters.TotalsTracker.Id,
                    Arg1 = factory.Parameters.Arg1,
                    Arg2 = factory.Parameters.Arg2,
                    Details = ex.ToString(),
                };
            }
            catch (Exception ex)
            {
                status = new Status(XfStatusCode.UnhandledOperationException, ex.Message)
                {
                    Id = factory.Parameters.TotalsTracker.Id,
                    Arg1 = factory.Parameters.Arg1,
                    Arg2 = factory.Parameters.Arg2,
                    Details = ex.ToString(),
                };
            }

            status.OpCode = opCode;
            return status;
        }
    }

    public IOperation Create(XfOpCode opCode)
    {
        if (_operationTable.TryGetValue(opCode, out var actionFunc))
        {
            return new SomeAction(this, actionFunc(), opCode);
        }

        return new SomeAction(this, new ErrorOperation($"Can't create the appropriate action for {opCode}."), XfOpCode.SdkCliError);
    }

    [GeneratedRegex(@"'([^']+)'", RegexOptions.CultureInvariant)]
    private static partial Regex PathInMessageRegex();
}
