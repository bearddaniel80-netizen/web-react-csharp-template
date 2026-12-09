FROM fedora:41

ARG TARGETARCH
# Set to a current Rider release; check jetbrains.com/rider/download
ARG RIDER_VERSION=2025.2

RUN dnf install -y \
      dotnet-sdk-8.0 \
      xorg-x11-server-Xvfb x11vnc openbox novnc python3-websockify \
      tar gzip git which procps-ng dbus-x11 \
      libXtst libXrender libXi freetype fontconfig alsa-lib gtk3 \
 && dnf clean all

# Rider has an arm64 Linux build; map TARGETARCH to JetBrains' naming
RUN case "${TARGETARCH}" in \
      arm64) SUFFIX="-aarch64" ;; \
      *)     SUFFIX="" ;; \
    esac \
 && curl -fsSL "https://download.jetbrains.com/rider/JetBrains.Rider-${RIDER_VERSION}${SUFFIX}.tar.gz" \
    | tar -xz -C /opt \
 && ln -s /opt/JetBrains\ Rider-* /opt/rider

RUN useradd -m developer
USER developer
WORKDIR /home/developer

ENV DISPLAY=:1 \
    DOTNET_CLI_TELEMETRY_OPTOUT=1 \
    RESOLUTION=1600x900x24

COPY --chown=developer start.sh /home/developer/start.sh
RUN chmod +x /home/developer/start.sh

EXPOSE 6080
CMD ["/home/developer/start.sh"]