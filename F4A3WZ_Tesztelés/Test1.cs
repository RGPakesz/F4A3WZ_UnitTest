using System;
using System.Collections.Generic;
using StudentPerformanceApp.Models;
using StudentPerformanceApp.Services;

namespace F4A3WZ_Tesztelés
{
    [TestClass]
    public sealed class F4A3WZ
    {
        private StudentPerformanceEvaluator _evaluator;
        private ScholarshipEvaluator _scholarship;

        [TestInitialize]
        public void Setup()
        {
            _evaluator = new StudentPerformanceEvaluator();
            _scholarship = new ScholarshipEvaluator();
        }

        [TestMethod]
        public void CalculateWeightedAverage_ValidData()
        {
            var records = new List<CourseRecord>
    {
        new CourseRecord { Grade = 5, Credit = 3 },
        new CourseRecord { Grade = 3, Credit = 2 }
    };

            var result = _evaluator.CalculateWeightedAverage(records);

            Assert.AreEqual(4, result);
        }

        // Null lista
        [TestMethod]
        public void CalculateWeightedAverage_Null_Throws()
        {
            Assert.ThrowsException<ArgumentNullException>(() =>
                _evaluator.CalculateWeightedAverage(null));
        }

        // Üres lista
        [TestMethod]
        public void CalculateWeightedAverage_Empty_Throws()
        {
            Assert.ThrowsException<ArgumentException>(() =>
                _evaluator.CalculateWeightedAverage(new List<CourseRecord>()));
        }

        // Érvénytelen jegy
        [TestMethod]
        public void CalculateWeightedAverage_InvalidGrade_Throws()
        {
            var records = new List<CourseRecord>
            {
                new CourseRecord { Grade = 6, Credit = 3 }
            };

            Assert.ThrowsException<ArgumentException>(() =>
                _evaluator.CalculateWeightedAverage(records));
        }

        // Érvénytelen kredit
        [TestMethod]
        public void CalculateWeightedAverage_InvalidCredit_Throws()
        {
            var records = new List<CourseRecord>
            {
                new CourseRecord { Grade = 5, Credit = 0 }
            };

            Assert.ThrowsException<ArgumentException>(() =>
                _evaluator.CalculateWeightedAverage(records));
        }

        // Elégtelen
        [TestMethod]
        public void DetermineClassification_Elegtelen()
        {
            var result = _evaluator.DetermineClassification(2.0);
            Assert.AreEqual("Elégtelen", result);
        }

        // Közepes
        [TestMethod]
        public void DetermineClassification_Kozepes()
        {
            var result = _evaluator.DetermineClassification(3.0);
            Assert.AreEqual("Közepes", result);
        }

        // Jó
        [TestMethod]
        public void DetermineClassification_Jo()
        {
            var result = _evaluator.DetermineClassification(4.0);
            Assert.AreEqual("Jó", result);
        }

        // Kiváló
        [TestMethod]
        public void DetermineClassification_Kivalo()
        {
            var result = _evaluator.DetermineClassification(4.8);
            Assert.AreEqual("Kiváló", result);
        }

        // Ösztöndíj lehetőség
        [TestMethod]
        public void Scholarship_Eligible_ReturnsTrue()
        {
            var result = _scholarship.IsEligible(4.2, 0);
            Assert.IsTrue(result);
        }
    }
}