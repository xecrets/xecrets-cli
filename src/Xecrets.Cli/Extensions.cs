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

using System.Text.Json;

using Xecrets.Cli.Public;
using Xecrets.Cli.Run;
using Xecrets.Slip39;

namespace Xecrets.Cli;

internal static class Extensions
{
    public static string Format(this string format, params object?[] args)
    {
        return string.Format(format, args);
    }

    public static bool VerifyCanWrite(this IFile file, Parameters parameters, out Status status)
    {
        if (!parameters.DesktopServices.CanWriteToFile(file, out string? reason))
        {
            status = new Status(XfStatusCode.CannotWrite, parameters, $"Can't write to '{file.Name}'. {reason}");
            return false;
        }

        if (file.IsNamedStdIo)
        {
            status = new Status(XfStatusCode.InvalidOption, "Writing to a named standard output stream is not supported.");
            return false;
        }

        status = Status.Success;
        return true;
    }

    /// <summary>
    /// Claim standard output for the current operation in the dry run if it writes to it, since output from more than
    /// one operation, or output mixed with logs redirected with --stdout, cannot be told apart. Call it once per
    /// operation, even if the operation writes more than once to standard output.
    /// </summary>
    /// <param name="parameters">The parameters of the run.</param>
    /// <param name="writesToStdout">True if the current operation writes to standard output.</param>
    /// <returns>Success, or a failure if standard output was already claimed.</returns>
    public static Status ClaimStdout(this Parameters parameters, bool writesToStdout)
    {
        if (!writesToStdout)
        {
            return Status.Success;
        }

        if (parameters.StdoutClaimed)
        {
            return parameters.IsStdoutLog
                ? new Status(XfStatusCode.NotSupported, parameters, StdoutLogConflictMessage)
                : new Status(XfStatusCode.NotSupported, parameters, "Only one output to stdout is supported per run.");
        }

        parameters.StdoutClaimed = true;
        return Status.Success;
    }

    public const string StdoutLogConflictMessage = "It's not supported to both redirect logs to standard output and a destination.";

    public static IFile FindFreeFile(this string fullPath, Parameters parameters)
    {
        return parameters.DesktopServices.FindFree(fullPath, parameters.Overwrite);
    }

    public static string ToDisplayName(this IFile file)
    {
        string displayName = Path.GetRelativePath(Environment.CurrentDirectory, file.FullName);
        return displayName.StartsWith("..") ? file.FullName : displayName;
    }

    public static object ToObject(this JsonElement element)
    {
        return element.ValueKind switch
        {
            JsonValueKind.String => element.GetString() ?? throw new InvalidOperationException("String value can't be null here."),
            JsonValueKind.Number => element.GetInt32(),
            JsonValueKind.True => true,
            JsonValueKind.False => false,
            _ => throw new ArgumentException($"Deserializing {element.ValueKind} is not supported here."),
        };
    }

    private static XfSubStatusCode ToXfSubStatusCode(this ErrorCode errorCode)
    {
        XfSubStatusCode subStatus = errorCode switch
        {
            ErrorCode.InsufficientShares => XfSubStatusCode.Slip39InsufficientShares,
            ErrorCode.InconsistentShares => XfSubStatusCode.Slip39InconsistentShares,
            ErrorCode.InvalidGroups => XfSubStatusCode.Slip39InvalidGroups,
            ErrorCode.InvalidFormat => XfSubStatusCode.Slip39InvalidFormat,
            ErrorCode.InvalidMnemonic => XfSubStatusCode.Slip39InvalidMnemonic,
            ErrorCode.InvalidChecksum => XfSubStatusCode.Slip39InvalidChecksum,
            ErrorCode.NoError => XfSubStatusCode.Success,
            _ => XfSubStatusCode.Unknown,
        };

        return subStatus;
    }

    public static Task<Status> Slip39Safe(Func<Status> operation)
    {
        try
        {
            return Task.FromResult(operation());
        }
        catch (Slip39Exception ex)
        {
            return Task.FromResult(new Status(XfStatusCode.Slip39Error, ex.ErrorCode.ToXfSubStatusCode(), ex.Message));
        }
    }

    public static string NormalizeDirectorySeparator(this string path)
    {
        return path.Replace('\\', Path.DirectorySeparatorChar).Replace('/', Path.DirectorySeparatorChar);
    }

    public static void AddOrReplace(this IList<PublicKey> publicKeys, PublicKey publicKey)
    {
        for (int i = 0; i < publicKeys.Count; i++)
        {
            if (publicKeys[i].Email == publicKey.Email)
            {
                publicKeys[i] = publicKey;
                return;
            }
        }
        publicKeys.Add(publicKey);
    }
}
