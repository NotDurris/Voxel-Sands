using UnityEngine;

public class Performance : MonoBehaviour {
  [SerializeField] private StatsSO stats;
  [SerializeField] private VoxelWorldController vwc;

  // Update is called once per frame
  void Update() {
    stats.currentFPS = OneDecimalPlace(1.0f / Time.deltaTime);
    stats.currentFrameTime = OneDecimalPlace(Time.deltaTime * 1000.0f) + "ms";
    uint[] voxelsCount = new uint[1];
    vwc.GetVoxelStatsBuffer().GetData(voxelsCount);
    stats.voxelCount = FormatNumber(voxelsCount[0]);
  }

  private string FormatNumber(uint num, int decimalPlaces = 1) {
    // Define the suffixes and their corresponding powers of 10
    string[] suffixes = { "", "k", "M", "B", "T" };
    long[] limits = { 1, 1000, 1000000, 1000000000, 1000000000000 };

    // Handle negative numbers (format the absolute value and add the negative sign later)
    bool isNegative = num < 0;
    double absNum = Mathf.Abs(num);

    // Define the format string based on the desired decimal places
    // e.g., "0" for 0 decimal places, "0.0" for 1, "0.00" for 2
    string format = $"0.{new string('0', decimalPlaces)}";
    if (decimalPlaces == 0) {
      format = "0"; // Special case for no decimals
    }

    // Iterate through the limits from largest to smallest (T -> B -> M -> k -> none)
    // We start from the largest index that is safe to access (suffixes.Length - 1)
    for (int i = limits.Length - 1; i >= 0; i--) {
      long limit = limits[i];
      string suffix = suffixes[i];

      // Check if the absolute number is greater than or equal to the current limit
      if (absNum >= limit) {
        // Calculate the abbreviated number
        double abbreviatedNum = absNum / limit;

        // Format the number and append the suffix
        string result = abbreviatedNum.ToString(format) + suffix;

        // Prepend the negative sign if the original number was negative
        if (isNegative) {
          return "-" + result;
        }

        return result;
      }
    }

    // Fallback for numbers less than 1 (or very small numbers, though the loop handles >= 1)
    // It should format the number with the requested decimal places and no suffix
    return absNum.ToString(format);
  }

  public static string OneDecimalPlace(float number) {
    // The "F1" format specifier means:
    // 'F' for Fixed-point notation.
    // '1' for one decimal digit after the decimal point.
    // It automatically handles rounding to the nearest one-tenth.
    return number.ToString("F1");
  }
}
