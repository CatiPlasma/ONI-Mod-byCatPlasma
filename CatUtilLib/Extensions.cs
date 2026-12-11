namespace CatUtilLib;

public static class Extensions
{
    extension(ref Tag tag)
    {
        public void Or(Tag fallback) => tag = tag.IsValid ? tag : fallback;

        public void NoNull() => tag = tag == null ? Tag.Invalid : tag;
    }
}
