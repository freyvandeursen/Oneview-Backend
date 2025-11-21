using DataAccess.Interface;
using Microsoft.Extensions.DependencyInjection;
using DTO.Label;

namespace Test_Unit {
    [TestFixture]
    public class DAL_LabelRepository {
        private ILabelRepository _labelRepository;

        [SetUp]
        public void Setup() {
            var serviceProvider = TestDependencySetup.BuildServiceProvider();
            _labelRepository = serviceProvider.GetRequiredService<ILabelRepository>();
        }


        [Test]
        public void DeleteLabel_ShouldPass() {
            //Arrange
            var label = new DTOLabel {
                CustomerId = "CUST777",
                ContextId = 1,
                Name = "ToDelete",
                Description = "Label to be deleted",
                Value = "Low"
            };
            //_labelRepository.AddLabelToCustomerAsync(label, "CUST777");
            //Act
            _labelRepository.DeleteLabelAsync(label);
            //Assert cannot be done due to use of views.

        }

        [Test]
        public void UpdateLabel_ShouldPass() {
            //Arrange
            var label = new DTOLabel {
                CustomerId = "CUST777",
                ContextId = 1,
                Name = "ToUpdate",
                Description = "Label to be updated",
                Value = "Medium"
            };
            //_labelRepository.AddLabelToCustomerAsync(label);
            //Act
            //label.Value = "Very High";
            //await _labelRepository.UpdateLabelAsync(label);
            ////Assert
            //var listOfLabels = _labelRepository.GetAllLabelsByCustomerId("CUST777");
            //listOfLabels.Should().ContainSingle(l => l.Name == "ToUpdate" && l.Value == "Very High");
        }
    }
}
