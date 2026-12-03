---
title: Getting Started
page_title: Telerik UI for WPF Agentic UI Generator - Getting Started
description: Learn how to install and configure the Telerik WPF MCP Server for the Agentic UI Generator. The server provides AI clients with specialized context about Telerik UI for WPF.
components: ["general"]
slug: ai-tools-getting-started
tags: telerik,WPF,ai,ai server,dotnetWPF,agentic ui generator
position: 1
---

# Getting Started with the Telerik WPF Agentic UI Generator

The Telerik WPF [Model Context Protocol (MCP) Server](https://modelcontextprotocol.io/introduction) delivers the Agentic UI Generator to MCP-compatible AI clients, providing specialized context about Telerik UI for WPF components.

The Agentic UI Generator uses this MCP server to help AI-powered integrated development environments (IDEs) and tools generate more accurate, tailored code that uses [Telerik UI for WPF components](https://www.telerik.com/WPF-ui) and APIs. You can ask complex questions about Telerik components, request specific implementations, and generate comprehensive code solutions.

## How to Install the Telerik WPF MCP Server

The MCP Server is available as a NuGet package and can be executed directly via the .NET 10 `dnx` command.

## Install with Telerik CLI (Recommended)

The easiest way to install and configure the Telerik WPF MCP Server is through the [Telerik CLI]({%slug telerik-cli%}). A single command line sets up the MCP server for your IDE automatically:

```powershell
telerik mcp config wpf
```

This command automatically creates or updates the `.mcp.json` configuration file for all supported IDEs. You can also specify a target IDE with the `--ide` option (for example, `telerik mcp config wpf --ide vscode`). For more details, see [how to install the WPF MCP server with Telerik CLI]({%slug telerik-cli%}#install-wpf-mcp-server).

## Install with .NET CLI Commands

Another approach to install the Telerik WPF MCP Server is to use the .NET 10 `dnx` command.

## Prerequisites

| Target Runtime | Required SDK | Invocation Method | Notes |
|----------------|--------------|-------------------|-------|
| .NET 10 | .NET 10 SDK (Preview 6 or newer) | `dnx` dynamic execution | No prior install step |

Common requirements:

* An [MCP-compatible client](https://modelcontextprotocol.io/clients) that supports MCP tools (latest version recommended).
* A WPF project targeting any supported .NET version, including .NET Framework. The .NET 10 SDK requirement applies to running the MCP server, not to the application's target framework.
* A valid [Telerik UI for WPF license key file]({%slug installing-license-key%}).

## Summary of Installation Approaches

| Aspect | .NET 10 |
|--------|---------|
| Availability of `dnx` | Available |
| Install Command | None (resolved on demand) |
| Executable Path | Handled by `dnx` |
| .mcp.json Command | `dnx` |
| .mcp.json Args | `Telerik.WPF.MCP`, `--yes` |
| Update Version | Handled by latest package resolved by `dnx` |
| Offline Use | Requires prior NuGet cache warm-up |

### .NET 10

No manual install step is needed. The `dnx` command will download and execute the NuGet package on demand.

## Server Configuration

### .NET 10 Configuration (`.mcp.json`)

Use these settings when configuring the server in your MCP client:

| Setting | Value |
|---------|-------|
| Package Name | `Telerik.WPF.MCP` |
| Type | `stdio` |
| Command | `dnx` |
| Arguments | `Telerik.WPF.MCP`, `--yes` |
| Server Name | `telerik-wpf-assistant` (customizable) |

### Workspace-Specific Setup

Add a `.mcp.json` file to your solution (root) folder. Choose the variant that matches your target .NET runtime:

#### .NET 10 Example (using `dnx`)

```json
{
  "servers": {
    "telerik-wpf-assistant": {
      "type": "stdio",
      "command": "dnx",
      "args": ["Telerik.WPF.MCP", "--yes"],
      "env": {
        "TELERIK_LICENSE_PATH": "<license-file-path>"
      }
    }
  }
}
```

You may substitute `TELERIK_LICENSE` instead of `TELERIK_LICENSE_PATH` (see License Configuration section below for details and recommendations). The `inputs` array is optional and not required for current functionality.

After saving the file, restart Visual Studio and enable the `telerik-wpf-assistant` tool in the [Visual Studio Copilot Chat tool selection dropdown](https://learn.microsoft.com/en-us/visualstudio/ide/mcp-servers?view=vs-2022#configuration-example-with-github-mcp-server).

![Telerik UI for WPF Agentic UI Generator setup in Visual Studio Copilot Chat tool selection](images/ai-mcp-server-0.png)

### Global Setup

To enable the server globally for all projects, add the `.mcp.json` file to your user directory (`%USERPROFILE%`, e.g., `C:\Users\YourName\.mcp.json`). Use the same `dnx` command and arguments shown in the .NET 10 workspace configuration above.

### Telerik Visual Studio Extension Setup:

The `.mcp.json` file can be created and updated by using the [Telerik Visual Studio Extension]({%slug radcontrols-for-wpf-vs-extensions-overview-wpf%}) menu in Visual Studio.

![Telerik UI for WPF Agentic UI Generator Telerik Visual Studio Extension menu with MCP server configuration options](images/ai-mcp-server-1.png)

The `Configure MCP Server Globally` option creates (or updates if existing) the global `%USERPROFILE%\.mcp.json` file and adds  the Telerik server entry.

The `Configure MCP Server for Solution` option is visible only if you have a project opened in Visual Studio. The option creates (or updates if existing) the  `.mcp.json` file in the solution directory.

The `Add/Update GitHub Copilot Instructions` option is visible only if you have a project opened in Visual Studio. The option creates (or updates if existing) a [repository `copilot-instructions.md` file for Visual Studio](https://docs.github.com/en/copilot/how-tos/configure-custom-instructions/add-repository-instructions?tool=visualstudio) in the `.github\` folder of the solution (`\SolutionDir\.github\copilot-instructions.md`), which includes extra context that is automatically used with the prompt given to the Copilot chat in Visual Studio.

## License Configuration

Add your [Telerik UI for WPF license key file]({%slug installing-license-key%}) using one of these options in the `env` section.

### Option 1: License File Path (Recommended)

Replace `<license-file-path>` with the path to your `telerik-license.txt` file:

```json
"env": {
  "TELERIK_LICENSE_PATH": "<license-file-path>"
}
```

The `<license-file-path>` should point to the `telerik-license.txt` file, usually in the AppData folder. Often it will look like:

`"TELERIK_LICENSE_PATH": "%appdata%/Telerik/telerik-license.txt"`

### Option 2: Direct License Key

Replace `<license-key>` with the contents of your license key file:

```json
"env": {
  "TELERIK_LICENSE": "<license-key>"
}
```

>note Option 1 is recommended unless you're sharing settings across different systems. Remember to [update your Telerik UI for WPF license key]({%slug installing-license-key%}#updating-your-license-key) when necessary.

## Visual Studio Usage

For complete setup instructions, see [Microsoft's guide to using MCP servers in Visual Studio](https://learn.microsoft.com/en-us/visualstudio/ide/mcp-servers).

After configuration and restart:

1. Open Copilot Chat.
2. Enable the `telerik-wpf-assistant` tool.
3. Grant permissions when prompted (per session, workspace, or always).

![Telerik UI for WPF Agentic UI Generator in Visual Studio Copilot Chat with the telerik-wpf-assistant tool enabled](images/ai-mcp-server-2.png)

Start fresh sessions for unrelated prompts to avoid context pollution. You can check the Output pane of Visual Studio for diagnostics (select output from GitHub Copilot).

![Telerik UI for WPF Agentic UI Generator Visual Studio Output pane showing GitHub Copilot diagnostics](images/ai-mcp-server-3.png)

## Troubleshooting

>warning **Known Issue: Hanging tool calls in Visual Studio**
> 
>When using Telerik AI tools in Visual Studio, GitHub Copilot may:
>- **hang** during tool invocation;
>- show UI for a successful tool response, but actually **fail silently**;
>- continue generation without waiting for **parallel tool calls**.
>In these cases, the response may be generated but not provided to the Copilot Agent UI.
>This is a known issue in Visual Studio Copilot, not related to Telerik MCP servers or AI tools, and does not reproduce in VS Code.
>For more details, see the [Visual Studio Developer Community issue about Copilot tool calls](https://developercommunity.visualstudio.com/t/Copilot-stopped-working-after-latest-upd/10936456).
>
>Microsoft has acknowledged the issue and marked it as **Fixed - Pending Release**. A future Visual Studio update is expected to resolve it.

## Usage

Begin prompts with any of these triggers to explicitly invoke the server:

- `/telerik` / `@telerik` / `#telerik`
- `/telerikwpf` / `@telerikwpf` / `#telerikwpf`
- `#telerik-wpf-assistant`

   
Grant permissions when prompted (per session, workspace, or always).

![Telerik UI for WPF Agentic UI Generator in Visual Studio Copilot Chat with the telerik-wpf-assistant tool enabled](images/ai-mcp-server-2.png)

Start fresh sessions for unrelated prompts to avoid context pollution.

You can check the Output pane of Visual Studio for diagnostics information related to Copilot. To display the relevant information, select to show output from GitHub Copilot.

![Telerik UI for WPF Agentic UI Generator Visual Studio Output pane showing GitHub Copilot diagnostics](images/ai-mcp-server-3.png)

## Sample Prompts

Examples you can try:

* `/telerik Give me an example of binding an ObservableCollection<Customer> to a RadGridView, including sorting and grouping.`
* `/telerikWPF Create a RadComboBox bound to a list of countries in MVVM, displaying country names but binding the SelectedValue to a CountryCode property.`
* `/telerik Show XAML and ViewModel code for a RadTreeView bound to a hierarchical ObservableCollection<Category> where each category contains products. Expand all categories by default.`

### Improving Server Usage

To increase the likelihood of the Telerik MCP server being used, add custom instructions to your AI tool:
- [GitHub Copilot repository custom instructions guide](https://docs.github.com/en/copilot/customizing-copilot/adding-repository-custom-instructions-for-github-copilot#about-repository-custom-instructions-for-github-copilot-chat)

## Number of Requests

@[template](/_contentTemplates/ai-coding-assistant.md#number-of-requests)

## Local AI Model Integration

You can use the Telerik WPF MCP server with local large language models (LLMs):

1. Run a local model, for example, through [the Ollama local LLM runtime](https://ollama.com).
2. Use a bridge package like [the MCP-LLM Bridge project for Ollama](https://github.com/patruff/ollama-mcp-bridge).
3. Connect your local model to the Telerik MCP server.

This setup allows you to use the Telerik WPF Agentic UI Generator without cloud-based AI models.
