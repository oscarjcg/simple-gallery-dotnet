FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY sg-dotnet/sg-dotnet.csproj sg-dotnet/
COPY tests/sg-dotnet.UnitTests/sg-dotnet.UnitTests.csproj tests/sg-dotnet.UnitTests/
COPY tests/sg-dotnet.UITests/sg-dotnet.UITests.csproj tests/sg-dotnet.UITests/
RUN dotnet restore tests/sg-dotnet.UnitTests/sg-dotnet.UnitTests.csproj \
 && dotnet restore tests/sg-dotnet.UITests/sg-dotnet.UITests.csproj

COPY sg-dotnet/ sg-dotnet/
COPY tests/ tests/

FROM build AS unit
RUN dotnet build tests/sg-dotnet.UnitTests -c Release --no-restore -nologo
ENTRYPOINT ["dotnet", "test", "tests/sg-dotnet.UnitTests", "-c", "Release", "--no-build", "-nologo", \
            "--logger", "trx;LogFileName=unit.trx", "--logger", "console;verbosity=normal", \
            "--results-directory", "/results"]

FROM build AS ui
RUN dotnet build tests/sg-dotnet.UITests -c Release --no-restore -nologo
RUN pwsh tests/sg-dotnet.UITests/bin/Release/net10.0/playwright.ps1 install --with-deps chromium
ENV RESULTS_DIR=/results
ENTRYPOINT ["dotnet", "test", "tests/sg-dotnet.UITests", "-c", "Release", "--no-build", "-nologo", \
            "--logger", "trx;LogFileName=ui.trx", "--logger", "console;verbosity=normal", \
            "--results-directory", "/results"]
