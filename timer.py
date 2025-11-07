#!/usr/bin/env python3
"""
10-Minute Timer
A simple countdown timer for 10 minutes with progress display.
"""

import time
import sys
from datetime import datetime, timedelta


def format_time(seconds):
    """Format seconds into MM:SS format."""
    minutes = seconds // 60
    secs = seconds % 60
    return f"{minutes:02d}:{secs:02d}"


def timer(duration_minutes=10):
    """
    Run a countdown timer for the specified duration.

    Args:
        duration_minutes: Duration in minutes (default: 10)
    """
    total_seconds = duration_minutes * 60
    start_time = datetime.now()
    end_time = start_time + timedelta(seconds=total_seconds)

    print(f"\n⏱️  {duration_minutes}分鐘計時器啟動!")
    print(f"開始時間: {start_time.strftime('%H:%M:%S')}")
    print(f"結束時間: {end_time.strftime('%H:%M:%S')}")
    print("=" * 50)

    try:
        for remaining in range(total_seconds, 0, -1):
            # Calculate progress bar
            progress = (total_seconds - remaining) / total_seconds
            bar_length = 30
            filled_length = int(bar_length * progress)
            bar = '█' * filled_length + '░' * (bar_length - filled_length)

            # Display countdown
            time_str = format_time(remaining)
            percent = int(progress * 100)

            sys.stdout.write(f'\r⏱️  剩餘時間: {time_str} [{bar}] {percent}%')
            sys.stdout.flush()

            time.sleep(1)

        # Timer complete
        print(f'\n\n✅ 計時完成! {duration_minutes}分鐘已到!')
        print(f"完成時間: {datetime.now().strftime('%H:%M:%S')}")
        print("=" * 50)

        # Play a simple beep (if supported)
        for _ in range(3):
            print('\a', end='')
            time.sleep(0.5)

    except KeyboardInterrupt:
        elapsed = total_seconds - remaining
        print(f'\n\n⚠️  計時器已停止')
        print(f"已經過時間: {format_time(elapsed)}")
        print(f"剩餘時間: {format_time(remaining)}")
        sys.exit(0)


if __name__ == "__main__":
    # Check if user provided custom duration
    if len(sys.argv) > 1:
        try:
            custom_minutes = int(sys.argv[1])
            timer(custom_minutes)
        except ValueError:
            print("錯誤: 請提供有效的分鐘數")
            sys.exit(1)
    else:
        # Default to 10 minutes
        timer(10)
