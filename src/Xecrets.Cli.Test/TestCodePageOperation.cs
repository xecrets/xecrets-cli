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

using AxCrypt.Abstractions;
using AxCrypt.Core.Runtime;
using AxCrypt.Fake;

using NUnit.Framework;

using Xecrets.Cli.Implementation;
using Xecrets.Cli.Log;
using Xecrets.Cli.Operation;
using Xecrets.Cli.Public;
using Xecrets.Cli.Run;

namespace Xecrets.Cli.Test;

[TestFixture]
internal class TestCodePageOperation
{
    [SetUp]
    public void SetUp()
    {
        TypeMap.Register.Singleton<IRuntimeEnvironment>(() => new FakeRuntimeEnvironment());
    }

    [Test]
    public void TheAnsiEncodingIsWindows1252WithoutACodePage()
    {
        using CancelSignal cancelSignal = new();
        using Parameters parameters = CreateParameters("XecretsCli", cancelSignal);

        Assert.That(parameters.AnsiEncoding.CodePage, Is.EqualTo(1252));
    }

    [Test]
    public async Task TheAnsiEncodingIsTheCodePageThatIsSet()
    {
        using CancelSignal cancelSignal = new();
        using Parameters parameters = CreateParameters("XecretsCli --code-page=1250", cancelSignal);
        parameters.CurrentOp = parameters.Parser.ParsedOps.Single();
        CodePageOperation operation = new();

        Assert.That((await operation.DryAsync(parameters)).IsSuccess);
        Assert.That((await operation.RealAsync(parameters)).IsSuccess);

        Assert.That(parameters.AnsiEncoding.CodePage, Is.EqualTo(1250));
    }

    [Test]
    public async Task ZeroIsWindows1252()
    {
        using CancelSignal cancelSignal = new();
        using Parameters parameters = CreateParameters("XecretsCli --code-page=0", cancelSignal);
        parameters.CurrentOp = parameters.Parser.ParsedOps.Single();
        parameters.AnsiEncoding = Encoding.GetEncoding(1250);
        CodePageOperation operation = new();

        Assert.That((await operation.RealAsync(parameters)).IsSuccess);

        Assert.That(parameters.AnsiEncoding.CodePage, Is.EqualTo(1252));
    }

    [TestCase("")]
    [TestCase("abc")]
    [TestCase("-1")]
    [TestCase("1250x")]
    [TestCase("12345")]
    [TestCase("70000")]
    public async Task InvalidCodePagesAreRejected(string codePage)
    {
        using CancelSignal cancelSignal = new();
        using Parameters parameters = CreateParameters($"XecretsCli --code-page={codePage}", cancelSignal);
        parameters.CurrentOp = parameters.Parser.ParsedOps.Single();

        Status status = await new CodePageOperation().DryAsync(parameters);

        Assert.That(status.StatusCode, Is.EqualTo(XfStatusCode.InvalidOption));
    }

    private static Parameters CreateParameters(string commandLine, CancelSignal cancelSignal)
    {
        CliServices cliServices = new(
            coreServices: null!,
            timeProvider: TimeProvider.System,
            cancelSignal: cancelSignal,
            consoleOut: new ConsoleOut(TextWriter.Null),
            splash: null!,
            buildUtc: null!,
            license: null!,
            licenseCandidates: null!,
            licenseLocator: null!,
            desktopServices: null!,
            inUseBy: null!,
            shamirsSecretSharing: null!);
        return new Parameters(new OptionsParser(commandLine), cliServices);
    }
}
