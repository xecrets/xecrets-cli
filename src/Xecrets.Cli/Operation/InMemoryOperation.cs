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

using Xecrets.Cli.Abstractions;
using Xecrets.Cli.Public;
using Xecrets.Cli.Run;

namespace Xecrets.Cli.Operation;

internal class InMemoryOperation : IExecutionPhases
{
    public Task<Status> DryAsync(Parameters parameters)
    {
        return Task.FromResult(AddInMemory(parameters));
    }

    public Task<Status> RealAsync(Parameters parameters)
    {
        return Task.FromResult(AddInMemory(parameters));
    }

    private static Status AddInMemory(Parameters parameters)
    {
        string[] parts = parameters.Arg1.Split(':');
        FileCategory type = parts[0] switch
        {
            "text" => FileCategory.Text,
            "image" => FileCategory.Image,
            "pdf" => FileCategory.Pdf,
            "other" => FileCategory.Other,
            _ => FileCategory.None,
        };

        if (parts.Length != 2 || type == FileCategory.None || !long.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out long maxBytes))
        {
            return new Status(XfStatusCode.InvalidOption, parameters, "'{0}' is not a valid in-memory option, use {{text|image|pdf|other}}:{{bytes}}.".Format(parameters.Arg1));
        }

        parameters.InMemory[type] = maxBytes;

        return Status.Success;
    }
}
