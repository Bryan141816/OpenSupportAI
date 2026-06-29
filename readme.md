# OpenSupportAI

OpenSupportAI is an ASP.NET Core Web API that provides an AI-powered support chat system using semantic search with vector embeddings. Instead of relying on keyword matching, it uses AI embeddings to understand the meaning of a user's question and retrieve the most relevant support answer from a knowledge base.

The project is designed to be self-hosted and runs entirely on your own machine using **Ollama**. It uses the **nomic-embed-text** embedding model to generate vector embeddings for semantic search.

---

## Features

* AI-powered semantic search
* Knowledge base management
* Add support questions and answers
* Search for relevant answers using vector embeddings
* Self-hosted using Ollama
* Built with ASP.NET Core Web API
* SQL Server vector storage

---

## How It Works

1. A support question and answer are added to the knowledge base.
2. The question is converted into a vector embedding using the **nomic-embed-text** model through Ollama.
3. The embedding is stored together with the question and answer.
4. When a user submits a question:

   * The user's question is converted into an embedding using the same model.
   * A vector similarity search is performed against the stored embeddings.
   * The most relevant answer is returned.

Because the search is semantic, users do not need to ask the exact same question to receive the correct answer.

---

## Requirements

* .NET 9 SDK (or the target version of the project)
* SQL Server with Vector support
* Ollama

---

## Installing Ollama

Download and install Ollama from the official website:

https://ollama.com

Verify the installation:

```bash
ollama --version
```

---

## Download the Embedding Model

OpenSupportAI requires the **nomic-embed-text** embedding model.

Pull the model:

```bash
ollama pull nomic-embed-text
```

Verify that it has been installed:

```bash
ollama list
```

Expected output:

```text
NAME
nomic-embed-text
```

---

## Start Ollama

Run the Ollama server:

```bash
ollama serve
```

By default, the API is available at:

```text
http://localhost:11434
```

---

## Configuration

Configure your `appsettings.json` as needed.

Example:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Your SQL Server Connection String"
  },
  "Ollama": {
    "BaseUrl": "http://localhost:11434",
    "EmbeddingModel": "nomic-embed-text"
  }
}
```

---

## Running the Project

Restore the project dependencies:

```bash
dotnet restore
```

Apply the database migrations:

```bash
dotnet ef database update
```

Run the application:

```bash
dotnet run
```

---

## Knowledge Base

Each knowledge base entry contains:

* Question
* Answer
* Vector Embedding

Example:

| Question                     | Answer                                                                       |
| ---------------------------- | ---------------------------------------------------------------------------- |
| How do I reset my password?  | Click **Forgot Password** on the login page and follow the instructions.     |
| What are your support hours? | Our support team is available Monday through Friday from 8:00 AM to 5:00 PM. |

When a new entry is added, the question is automatically converted into a vector embedding before being stored.

---

## API Capabilities

The current API supports:

* Adding knowledge base entries
* Searching for the most relevant answer using semantic vector search
