# Quantlab PostMon

### Overview

Aggregate trades in a data file and post output to a designated output file.


This my solution to Quantlab's recruitment excercise from 2015. 
I have previously held this in a private repo and I update it occassionaly since it is a good project for experimenting with different concepts.
The solution is very over engineered and that is simply because of the previously stated reason. I use the project to test out ideas and concepts I am thinking of, for instance this solution now provides ability to upload the output file to an AWS S3 bucket.

### Architectural Requirements
- No loading of entire file into memory i.e. file contents must be streamed
- Minimal GC impact 
- Configurable

### Features
- Configurable Processors
- Configurable File Schema
- Cross Platform (designed for Windows / Linux / MacOS)

### Design Process 
The app is a .NET worker service with a core library containing the main functionality. Having a core library allows the functionality to be used in a variety of ways, including worker serivces, console apps or GUI based apps. 
The core library contains two processors; 
  - Blocking 
  - Disruptor
  
**Blocking Processor** 
<p> Blocking processor makes use of the pipeline processing architecture. A thread is created for the three (3) stages of processing. Each thread generates an output object which is placed in the thread safe blocking collection. If the blocking collection becomes full due to a stage back pressuring the other stages would be blocked from caching their output object.
The advantage is that chunks of the file could be loaded quickly into memory
The disadvantage of this is architecture is that if the stages are not discreetly defined we could have problems with latency or thread starvation.</>

**Disruptor Processor** 



