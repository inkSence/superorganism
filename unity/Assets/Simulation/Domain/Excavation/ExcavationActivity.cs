using System;

namespace Superorganism.Domain
{
    // One contact bout is a single stimulus. Value semantics keep forked workers independent.
    internal struct ExcavationActivity
    {
        private bool touching;
        private int lastObservation, nextContact;
        public double Activation { get; private set; }

        public double Observe(int age, bool contact, ExcavationRules rules)
        {
            Activation *= Math.Pow(.5, (age - lastObservation) / (double)rules.ActivationHalfLife);
            lastObservation = age;
            if (contact && !touching && age >= nextContact)
            {
                Activation = Math.Min(2, Activation + 1);
                nextContact = age + 20;
            }
            touching = contact;
            return Activation;
        }
    }
}
