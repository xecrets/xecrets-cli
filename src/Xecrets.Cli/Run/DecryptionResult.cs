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

using System.Text;

namespace Xecrets.Cli.Run;

/// <summary>
/// Where a file was decrypted to, and what was kept in memory instead of written to the file, if anything.
/// </summary>
/// <param name="InMemoryCategory">The category of the data written to standard output instead of to the file, or <see
/// cref="FileCategory.None"/> if it was written to the file.</param>
/// <param name="TextEncoding">The encoding that text written to standard output was detected to be in before it was
/// converted to UTF-8, or null if it was not text.</param>
/// <param name="InMemorySize">The size in bytes of the data written to standard output, as it was decrypted, or 0 if it
/// was written to the file.</param>
/// <param name="ToStore">The store written to, which is standard output for data kept in memory.</param>
internal sealed record DecryptionResult(FileCategory InMemoryCategory, Encoding? TextEncoding, long InMemorySize, IFile ToStore);
