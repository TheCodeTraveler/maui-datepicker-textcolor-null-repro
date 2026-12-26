#!/usr/bin/env bash
# usage: run-android.sh <apk> <output folder>
# Runs every case in its own app process on the booted emulator and takes a picture of each step
apk="$1"
output="$2"
package="com.example.datepickertextcolorrepro"
mkdir -p "$output"
[ -n "$apk" ] || { echo "No signed APK found."; exit 1; }

timeout 300 adb install -r "$apk" || { sleep 10; timeout 300 adb install -r "$apk"; } || exit 1
{ echo "API $(adb shell getprop ro.build.version.sdk | tr -d '\r')"; adb shell getprop ro.build.fingerprint | tr -d '\r'; } | tee "$output/device.txt"
adb logcat -G 16M

for case in DatePicker TimePicker DatePicker-Workaround DatePicker-Style; do
    log="$output/$case.log"
    adb logcat -c
    # Streamed to the file, because a dump of the whole buffer can be cut off on a busy emulator
    adb logcat -v threadtime > "$log" &
    logcat=$!
    adb shell am start -W -S -n "$package/.MainActivity" --es case "$case" > /dev/null

    pictured=" "
    deadline=$((SECONDS + 120))
    while [ $SECONDS -lt $deadline ]; do
        for step in $(grep -a "REPRO $case STEP " "$log" | awk '{print $NF}' | tr -d '\r'); do
            [[ "$pictured" == *" $step "* ]] && continue
            pictured+="$step "
            sleep 1
            adb exec-out screencap -p > "$output/$case-$step.png"
        done
        grep -aqE "REPRO $case (DONE|FAILED)|E AndroidRuntime: +Process: $package," "$log" && break
        sleep 0.5
    done
    sleep 1
    kill $logcat 2> /dev/null
    grep -a "REPRO $case " "$log" | sed "s/^.*REPRO $case /REPRO $case /" | tr -d '\r' | tee -a "$output/facts.txt"
    grep -a "E AndroidRuntime" "$log" | head -30
    adb shell am force-stop "$package"
done
