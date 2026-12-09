FROM codercom/code-server:latest

USER root
# .NET SDK (adjust the version to match your API project)
RUN apt-get update \
 && apt-get install -y --no-install-recommends wget ca-certificates \
 && wget https://dot.net/v1/dotnet-install.sh -O /tmp/dotnet-install.sh \
 && bash /tmp/dotnet-install.sh --channel 8.0 --install-dir /usr/share/dotnet \
 && ln -s /usr/share/dotnet/dotnet /usr/local/bin/dotnet \
 && rm -rf /var/lib/apt/lists/* /tmp/dotnet-install.sh

USER coder
ENV DOTNET_CLI_TELEMETRY_OPTOUT=1
# C# language support from Open VSX (code-server can't use Microsoft's marketplace)
RUN code-server --install-extension muhammad-sammy.csharp

WORKDIR /home/coder/project
EXPOSE 8080