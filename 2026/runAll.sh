cd src/ &&
for f in *.cs; do printf "$f\n" && dotnet "$f"; done
