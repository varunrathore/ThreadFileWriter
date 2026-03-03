Thread File Writer
Overview

This project is a .NET 6 console application that demonstrates safe multithreaded programming with synchronized access to a shared file resource.

The application:

Creates a log file at /log/out.txt

Initializes the file with a timestamped entry

Launches 10 concurrent worker threads

Each thread appends 10 lines

Ensures sequential line numbering (0–100)

Uses synchronized file access

Runs inside a Linux Docker container


Step to run the application:

1. Build the Docker image:

docker build -t thread-writer .

2. Run the Docker container:

Run
macOS / Linux

mkdir -p ~/junk
docker run -it -v ~/junk:/log thread-writer

Windows

mkdir C:\junk
docker run -it -v C:\junk:/log thread-writer 

3. Verify the output:

macOS / Linux

cat ~/junk/out.txt

Windows

type C:\junk\out.txt