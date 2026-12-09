using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Fallout.Common.Tooling;
using Fallout.Common.Utilities;
using Fallout.Common.Utilities.Collections;
using Serilog;
using Serilog.Events;

namespace Nuka.Cola.Tooling;

public class ToolExException(IProcess process, bool includeOutputInMessage = false)
    : Exception(FormatMessage(process, includeOutputInMessage))
{
    private static string FormatMessage(IProcess process, bool includeOutputInMessage)
    {
        const string indentation = "   ";

        var messageBuilder = new StringBuilder()
            .AppendLine($"Process '{Path.GetFileName(process.FileName)}' exited with code {process.ExitCode}.")
            .AppendLine($"{indentation}> {process.FileName.DoubleQuoteIfNeeded()} {process.Arguments}")
            .AppendLine($"{indentation}@ {process.WorkingDirectory}");

        if (includeOutputInMessage)
        {
            var errorOutput = process.Output.Where(x => x.Type == OutputType.Err).ToList();
            if (errorOutput.Count > 0)
            {
                messageBuilder.AppendLine("Error output:");
                errorOutput.ForEach(x => messageBuilder.Append(indentation).AppendLine(x.Text));
            }
            else if (Log.IsEnabled(LogEventLevel.Verbose))
            {
                messageBuilder.AppendLine("Standard output:");
                process.Output.ForEach(x => messageBuilder.Append(indentation).AppendLine(x.Text));
            }
        }

        return messageBuilder.ToString();
    }

    internal IProcess Process { get; } = process;

    public int ExitCode { get; } = process.ExitCode;
}