# claw
Consolidated Live Analytics Workspace

## Goal

Build a [Model Context Protocol](https://modelcontextprotocol.io) (MCP) server that generates reports. Any MCP-compatible client, such as an AI assistant or IDE, should be able to connect to it, request a report in plain language, and get back a consistent result built from live data.

The server handles data access, calculations, and formatting. The AI client handles the conversation: working out what the user needs, choosing the right report, and explaining the results.

## What it should do

- **List available reports**, with the parameters each one accepts.
- **Generate reports on request** from live data, using parameters such as date range, filters, and grouping.
- **Connect to multiple data sources** through a common interface, so sources can be added without changing existing reports.
- **Return useful formats**: structured data for the AI client, and readable output for people.

## Guiding principles

- **Accurate:** figures come from queries and code, never from the AI model's guesses.
- **Reproducible:** the same parameters and the same data produce the same report.
- **Traceable:** every report states its data sources, its parameters, and when it was generated.
- **Secure:** access to data sources is read-only by default, and credentials are never exposed to the client or committed to the repository.
- **Extensible:** adding a report means adding a definition, not changing the server core.

## Success criteria

The first version is complete when a user can connect an MCP client, ask which reports are available, and generate at least one report from a live data source without writing a query.

## Status

Planning. No server code has been written yet.
