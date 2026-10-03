# Developer & Technical Documentation

This document provides a technical guide to the **TriviaApp** application's architecture and execution.

---

## System Architecture

The application is an asynchronous C# console application fetching dynamic content from a public REST API.

```mermaid
graph TD
    App[Main Loop] -->|Build URL| Api[ApiRequest]
    Api -->|GET Request| OpenTDB[opentdb.com API]
    OpenTDB -->|JSON Response| Api
    Api -->|Deserialize| Models[TriviaResponse & TriviaQuestion]
    Models -->|Decode HTML & Shuffle| App
    App -->|Render Choices| User
```

---

## Directory Structure & File Roles

```
.
├── main.cs             # Core application code, ApiRequest service, and Models
├── TriviaApp.csproj    # C# Project definition
├── README.md           # General overview
└── Documentation.md    # Technical documentation
```

---

## Workflow

The execution flow of TriviaApp:
1. **Initialization**: The menu runs, presenting categories loaded in an internal `Dictionary`.
2. **Action Trigger**: The user inputs category and amount choices. The URL is formatted.
3. **Processing**: `ApiRequest.GetDataAsync` triggers a GET request. The response is deserialized into `TriviaResponse`. String extensions (`DecodeHtmlEntities`) use regex and `WebUtility` to clean up text.
4. **Output Generation**: Questions and shuffled `AllAnswers` are rendered sequentially to the console, grading the user's numeric inputs in real-time.

---

## Launcher Compilation Guide

If you need to compile or run the TriviaApp executable, use the standard .NET CLI.

### Compilation or Execution Commands

Execute the following commands in order within your terminal:

```powershell
# Build for release
dotnet build -c Release

# Run directly during development
dotnet run
```
