# TriviaApp

[![License: AGPL v3](https://img.shields.io/badge/License-AGPL_v3-blue.svg)](LICENSE)
[![Platform: Windows](https://img.shields.io/badge/Platform-Windows-0078D6.svg?logo=windows&logoColor=white)](#)

A C# console application that tests your knowledge by querying the Open Trivia Database API for real-time questions across dozens of categories.

---

## Features

- **24+ Categories**: Choose from categories like General Knowledge, Film, Music, Science, Anime, and more.
- **Real-Time API Fetching**: Uses `HttpClient` to pull JSON questions directly from `opentdb.com`.
- **HTML Entity Decoding**: Automatically sanitizes special characters from the external API to ensure text displays perfectly in the console.

---

## Quick Start

1. Clone or download the repository.
2. Ensure the .NET SDK is installed.
3. Run `dotnet run` in the terminal to launch the interactive game loop.

---

## Configuration Details

No API key or authentication is required! The application directly requests the public Open Trivia Database endpoints (e.g., `https://opentdb.com/api.php?amount=10&category=9`). 

---

## Usage Guidelines

- Start the application and select to either see categories or play.
- Choose a category code (9-32) or type `8` for Any.
- Select the number of questions (between 5 and 20).
- For each question, type the number corresponding to your chosen answer and press enter to see if you were correct!

---

## Technical Documentation

For developers interested in directory structures, code architecture, or compilation guidelines, please refer to the **[Documentation.md](Documentation.md)** file.

---

## License

This project is licensed under the **GNU Affero General Public License Version 3 (AGPLv3)**. See the LICENSE file for details.
