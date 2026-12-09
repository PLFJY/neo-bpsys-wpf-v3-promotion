param([Parameter(Mandatory)][string]$Path)
$ErrorActionPreference = 'Stop'
$recordingPath = (Resolve-Path -LiteralPath $Path).Path
$probe = & ffprobe -v error -count_frames -show_entries 'format=duration,size:stream=codec_name,width,height,r_frame_rate,avg_frame_rate,nb_read_frames' -of json $recordingPath
if ($LASTEXITCODE -ne 0) { throw 'ffprobe could not read the recording' }
$metadata = $probe | ConvertFrom-Json
& ffmpeg -v error -i $recordingPath -f null NUL
if ($LASTEXITCODE -ne 0) { throw 'Full recording decode failed' }
$video = @($metadata.streams | Where-Object width)[0]
$duration = [double]::Parse($metadata.format.duration, [Globalization.CultureInfo]::InvariantCulture)
$report = [ordered]@{
    file = $recordingPath
    checkedAt = [DateTimeOffset]::Now.ToString('O')
    fullDecodeSucceeded = $true
    codec = $video.codec_name
    width = $video.width
    height = $video.height
    durationSeconds = $duration
    decodedFrames = [int]$video.nb_read_frames
    observedFramesPerSecond = [math]::Round(([int]$video.nb_read_frames / $duration), 3)
    reportedRate = $video.r_frame_rate
    note = 'Decoded frame count / container duration; verify visible actions and interpolation/duplication separately. No visual acceptance is implied.'
}
$report | ConvertTo-Json | Set-Content -LiteralPath ($recordingPath + '.probe.json') -Encoding utf8
$report | ConvertTo-Json
