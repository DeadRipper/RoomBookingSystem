using NUnit.Framework;
using RBA.DBase.Security;

namespace RBA.DBase.Tests
{
    internal class PasswordHasherTests
    {
        [Test]
        public void Hash_IsNotPlaintext_AndIsSalted()
        {
            var a = PasswordHasher.Hash("secret");
            var b = PasswordHasher.Hash("secret");

            Assert.That(a, Does.Not.Contain("secret"));
            Assert.That(a, Is.Not.EqualTo(b));
        }

        [Test]
        public void Verify_CorrectPassword_ReturnsTrue()
        {
            var stored = PasswordHasher.Hash("secret");

            Assert.That(PasswordHasher.Verify("secret", stored, out var needsRehash), Is.True);
            Assert.That(needsRehash, Is.False);
        }

        [Test]
        public void Verify_WrongPassword_ReturnsFalse()
        {
            var stored = PasswordHasher.Hash("secret");

            Assert.That(PasswordHasher.Verify("other", stored, out _), Is.False);
        }

        [Test]
        public void Verify_LegacyPlaintext_MatchesOnceAndRequestsRehash()
        {
            Assert.That(PasswordHasher.Verify("admin123", "admin123", out var needsRehash), Is.True);
            Assert.That(needsRehash, Is.True);
            Assert.That(PasswordHasher.Verify("wrong", "admin123", out _), Is.False);
        }
    }
}
