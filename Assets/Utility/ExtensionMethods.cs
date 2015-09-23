
public static class ExtensionMethods {

	public static bool Contains<T>(this T[] array, T element) {
		return System.Array.Exists(array, e => e.Equals(element));
	}
}
