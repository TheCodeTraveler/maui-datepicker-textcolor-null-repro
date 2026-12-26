#!/usr/bin/env bash
# usage: run-ios.sh <Repro.app> <output folder>
# Runs every case in its own app process on a new simulator and takes a picture of each step
app="$1"
output="$2"
bundle="com.example.datepickertextcolorrepro"
mkdir -p "$output"
[ -n "$app" ] || { echo "No app found."; exit 1; }

device=$(xcrun simctl create repro com.apple.CoreSimulator.SimDeviceType.iPhone-17-Pro com.apple.CoreSimulator.SimRuntime.iOS-27-2) || exit 1
trap 'xcrun simctl delete "$device"' EXIT
xcrun simctl bootstatus "$device" -b > /dev/null
xcrun simctl install "$device" "$app" || exit 1
xcrun simctl getenv "$device" SIMULATOR_RUNTIME_VERSION | tee "$output/device.txt"

for case in DatePicker TimePicker DatePicker-Workaround DatePicker-Style; do
    log="$output/$case.log"
    : > "$log"
    SIMCTL_CHILD_REPRO_CASE=$case xcrun simctl launch --console --terminate-running-process "$device" "$bundle" > "$log" 2>&1 &
    launch=$!
    pictured=" "
    for _ in $(seq 1 450); do
        # iOS puts the time and the process name before each line that the app writes
        for step in $(grep -a "REPRO $case STEP " "$log" | awk '{print $NF}' | tr -d '\r'); do
            if [[ "$pictured" != *" $step "* ]]; then
                xcrun simctl io "$device" screenshot "$output/$case-$step.png"
                pictured+="$step "
            fi
        done
        grep -aqE "REPRO $case (DONE|FAILED)" "$log" && break
        kill -0 $launch 2> /dev/null || break
        sleep 0.2
    done
    xcrun simctl terminate "$device" "$bundle" 2> /dev/null
    wait $launch
    grep -a "REPRO $case " "$log" | sed "s/^.*REPRO $case /REPRO $case /" | tr -d '\r' | tee -a "$output/facts.txt"
done
