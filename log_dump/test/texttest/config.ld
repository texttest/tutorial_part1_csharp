# The System Under Test: the program dotnet built, in the artifacts folder at the top of the tutorial.
# Build it first: 'dotnet build' in the log_dump folder
executable:${TEXTTEST_ROOT}/../../../artifacts/bin/LogDump/debug/LogDump.dll

# Runs it with the 'dotnet' command
interpreter:dotnet

# Naming scheme to use for files for stdin,stdout and stderr
filename_convention_scheme:standard

# Expanded name to use for application
full_name:Log Dump
