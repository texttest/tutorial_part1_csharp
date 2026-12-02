# The System Under Test: the program dotnet built, in the artifacts folder at the top of the tutorial.
# Build it first: 'dotnet build' in the log_dump folder
executable:${TEXTTEST_ROOT}/../../../artifacts/bin/LogDump/debug/LogDump.dll

# Runs it with the 'dotnet' command
interpreter:dotnet

# Naming scheme to use for files for stdin,stdout and stderr
filename_convention_scheme:standard

# Expanded name to use for application
full_name:Log Dump

# Copy the test's log files into the sandbox, for the program to find through LOG_LOCATION (see environment.ld)
copy_test_path:logs

# Check what's in the archive the program made, using ReadDump in test/ReadDump
[collate_file]
dump:logs.zip
[end]

[collate_script]
dump:dotnet ${TEXTTEST_ROOT}/../../../artifacts/bin/ReadDump/debug/ReadDump.dll
[end]

[run_dependent_text]
dump:{INTERNAL writedir}
[end]
