#!/usr/bin/env bash
# usage: check.sh <folder with facts.txt>
# BUG: the bug shows. CONTROL: what must work. FIX: what the workaround must do.
facts="$1/facts.txt"
failed=0

color() { grep -aF "REPRO $1 stage=$2 " "$facts" | tail -1 | sed -n 's/.*nativeTextColor=\(#[0-9A-F]*\).*/\1/p'; }

# usage: expect <description> <case> <stage> <color>
expect() {
    local actual result=OK
    actual=$(color "$2" "$3")
    [ -n "$actual" ] && [ "$actual" = "$4" ] || result=FAIL
    grep -aqF "REPRO $2 DONE" "$facts" || result=FAIL
    echo "$result $1 ($2, $3: ${actual:-no line}, expected ${4:-no line})"
    [ "$result" = OK ] || failed=1
}

red="#FFFF0000"
blue="#FF0000FF"

for case in DatePicker TimePicker DatePicker-Workaround; do
    [ "$(color $case never-set)" != "$red" ] || { echo "FAIL $case starts red"; failed=1; }
    expect "CONTROL: red is shown" $case red $red
done

expect "BUG: DatePicker stays red after null" DatePicker null $red
expect "CONTROL: TimePicker goes back after null" TimePicker null "$(color TimePicker never-set)"
expect "FIX: DatePicker goes back after null" DatePicker-Workaround null "$(color DatePicker-Workaround never-set)"

expect "CONTROL: the style's color is shown" DatePicker-Style style $blue
expect "CONTROL: ClearValue goes back to the style's color" DatePicker-Style cleared $blue
expect "BUG: null stays red also with a style" DatePicker-Style null $red

exit "$failed"
