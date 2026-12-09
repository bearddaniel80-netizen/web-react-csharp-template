# toolbox/eclipse/tool.ps1
@{
    Kind        = 'custom'
    Category    = 'IDE'
    Description = 'Jet Brains IDE.'

    Action      = {
        param($t)

        $image = 'toolbox_rider'

        if (-not (Test-Path "$($t.Dir)/Dockerfile")) {
            throw "Missing $($t.Dir)/Dockerfile"
        }

        Invoke-Docker build --build-arg TARGETARCH=arm64 -t $image $t.Dir
        Invoke-Docker run --rm -it `
            -p 127.0.0.1:6080:6080 `
            --shm-size=1g `
            $image

        Write-Host "Rider is running at http://localhost:6080"
    }
}