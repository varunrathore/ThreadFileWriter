Developer Technical Notes

Project: Thread File Writer
Runtime: .NET 6
Execution Environment: Linux Docker Container

1. Problem Statement

Write a C# console application that demonstrates thread-safe file writing.
The application should:

Create a log file at /log/out.txt

Launch 10 worker threads

Each thread writes 10 lines to the file

Each line must contain:

Line number (1-100)

Thread ID

Timestamp (HH:mm:ss.fff)

All file operations must be thread-safe

2. Architecture

FileLogger Class

Handles all file operations

Uses private object lock for synchronization

Thread-safe WriteLine method

Program Class

Main entry point

Initializes logger

Creates 10 worker tasks

Waits for all tasks to complete

Worker Method

Runs in each thread

Calls logger.WriteLine 10 times

3. Implementation Details

File Path

Fixed at /log/out.txt (Linux path)

Directory /log is created if it doesn't exist

File is recreated on each run

Synchronization

lock (_lock) ensures only one thread writes at a time

Prevents race conditions

Ensures file integrity

File Access

FileStream with FileMode.Append

FileShare.None prevents other processes from accessing

 StreamWriter for efficient writing

Timestamp Format

HH:mm:ss.fff (24-hour format with milliseconds)

4. Docker Configuration

Dockerfile

Base image: mcr.microsoft.com/dotnet/sdk:6.0

Build context: Entire project directory

Output: /app/out directory

Runtime: mcr.microsoft.com/dotnet/runtime:6.0

Entry point: dotnet ThreadFileWriter.dll

Docker Compose

Single container setup

Volume mapping: ./log:/log

Allows easy log file access

5. Testing

Build

docker build -t thread-writer .

Run
macOS / Linux

mkdir -p ~/junk
docker run -it -v ~/junk:/log thread-writer

Windows

mkdir C:\junk
docker run -it -v C:\junk:/log thread-writer

Verify Output

macOS / Linux

cat ~/junk/out.txt

Windows

type C:\junk\out.txt

Expected output:

100 lines total

Line numbers 1-100 in order

Thread IDs 1-10

Timestamps in correct format

6. Performance Considerations

Lock Granularity

Lock is held only during file write

Minimal lock duration

High concurrency

File I/O Optimization

StreamWriter buffers writes

FileStream with appropriate buffering

No unnecessary file operations

7. Error Handling

Global exception handler

Catches unhandled exceptions

Logs error to console

Worker exception handling

Catches thread-specific exceptions

Logs error to console

File I/O error handling

Try-catch blocks around file operations

Logs errors without crashing


8. Key Takeaways

Use private object locks for thread synchronization

FileStream with FileMode.Append for thread-safe writing

Minimal lock duration maximizes concurrency

Always handle file I/O errors gracefully

Docker volumes for persistent data

9. Files

ThreadFileWriter.csproj - Project configuration

Program.cs - Main application logic

FileLogger.cs - Thread-safe file writing

DockerFile - Docker build instructions

DeveloperTechnicalNotes.md - This file