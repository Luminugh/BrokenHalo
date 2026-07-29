using NUnit.Framework;
using UnityEngine;

/// <summary>
/// Tests for <see cref="CharacterPrefs"/> validation and index logic.
/// </summary>
[TestFixture]
public class CharacterPrefsTests
{
    [SetUp]
    public void SetUp()
    {
        CharacterPrefs.Clear();
    }

    [TearDown]
    public void TearDown()
    {
        CharacterPrefs.Clear();
    }

    [Test]
    public void GetFlatIndex_Defaults_ReturnsZero()
    {
        int result = CharacterPrefs.GetFlatIndex(5);
        Assert.AreEqual(0, result);
    }

    [Test]
    public void GetFlatIndex_Variant1_Skin1_Returns3()
    {
        CharacterPrefs.SaveSelection(1, 1);
        int result = CharacterPrefs.GetFlatIndex(5);
        Assert.AreEqual(3, result);
    }

    [Test]
    public void GetFlatIndex_Variant2_Skin0_Returns4()
    {
        CharacterPrefs.SaveSelection(2, 0);
        int result = CharacterPrefs.GetFlatIndex(5);
        Assert.AreEqual(4, result);
    }

    [Test]
    public void GetFlatIndex_OutOfRange_ClampsToMax()
    {
        CharacterPrefs.SaveSelection(100, 1);
        int result = CharacterPrefs.GetFlatIndex(3);
        Assert.AreEqual(5, result);
    }

    [Test]
    public void GetFlatIndex_ZeroVariants_ReturnsZero()
    {
        CharacterPrefs.SaveSelection(0, 0);
        int result = CharacterPrefs.GetFlatIndex(0);
        Assert.AreEqual(0, result);
    }

    [Test]
    public void Validate_ClampsIndex()
    {
        CharacterPrefs.SelectedIndex = 99;
        CharacterPrefs.Validate(3);
        Assert.Less(CharacterPrefs.SelectedIndex, 3);
    }

    [Test]
    public void Validate_ClampsSkinTone()
    {
        CharacterPrefs.SelectedSkinTone = 5;
        CharacterPrefs.Validate(3);
        Assert.AreEqual(1, CharacterPrefs.SelectedSkinTone);
    }

    [Test]
    public void Validate_NegativeIndex_BecomesZero()
    {
        CharacterPrefs.SelectedIndex = -5;
        CharacterPrefs.Validate(3);
        Assert.AreEqual(0, CharacterPrefs.SelectedIndex);
    }

    [Test]
    public void Validate_NegativeSkinTone_BecomesZero()
    {
        CharacterPrefs.SelectedSkinTone = -3;
        CharacterPrefs.Validate(3);
        Assert.AreEqual(0, CharacterPrefs.SelectedSkinTone);
    }

    [Test]
    public void Validate_ValidValues_Unchanged()
    {
        CharacterPrefs.SaveSelection(1, 1);
        CharacterPrefs.Validate(5);
        Assert.AreEqual(1, CharacterPrefs.SelectedIndex);
        Assert.AreEqual(1, CharacterPrefs.SelectedSkinTone);
    }

    [Test]
    public void SaveSelection_StoresCorrectValues()
    {
        CharacterPrefs.SaveSelection(2, 1);
        Assert.AreEqual(2, CharacterPrefs.SelectedIndex);
        Assert.AreEqual(1, CharacterPrefs.SelectedSkinTone);
    }

    [Test]
    public void Clear_RemovesAllKeys()
    {
        CharacterPrefs.SaveSelection(2, 1);
        CharacterPrefs.Clear();
        Assert.AreEqual(0, CharacterPrefs.SelectedIndex);
        Assert.AreEqual(0, CharacterPrefs.SelectedSkinTone);
    }
}
