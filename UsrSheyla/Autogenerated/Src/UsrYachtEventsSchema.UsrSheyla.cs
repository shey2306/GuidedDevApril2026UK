namespace Terrasoft.Configuration
{

	using System;
	using System.Collections.Generic;
	using System.Collections.ObjectModel;
	using System.Globalization;
	using Terrasoft.Common;
	using Terrasoft.Core;
	using Terrasoft.Core.Configuration;

	#region Class: UsrYachtEventsSchema

	/// <exclude/>
	public class UsrYachtEventsSchema : Terrasoft.Core.SourceCodeSchema
	{

		#region Constructors: Public

		public UsrYachtEventsSchema(SourceCodeSchemaManager sourceCodeSchemaManager)
			: base(sourceCodeSchemaManager) {
		}

		public UsrYachtEventsSchema(UsrYachtEventsSchema source)
			: base( source) {
		}

		#endregion

		#region Methods: Protected

		protected override void InitializeProperties() {
			base.InitializeProperties();
			UId = new Guid("c15ae2d6-692a-4eda-9ee5-9e988be3a617");
			Name = "UsrYachtEvents";
			ParentSchemaUId = new Guid("50e3acc0-26fc-4237-a095-849a1d534bd3");
			CreatedInPackageId = new Guid("3eb3d14f-f2de-464a-967a-222fa3fd6456");
			ZipBody = new byte[] { 31,139,8,0,0,0,0,0,4,0,141,146,111,139,211,64,16,198,223,11,249,14,67,94,37,80,22,207,151,86,15,108,173,114,112,168,152,244,64,196,23,219,205,52,93,217,236,134,157,77,207,42,253,238,238,159,94,109,114,39,58,16,72,102,159,253,205,60,147,209,188,67,234,185,64,168,209,90,78,102,235,216,210,232,173,108,7,203,157,52,58,251,149,129,143,129,164,110,161,58,144,195,110,126,145,185,188,213,117,70,255,237,204,34,91,105,39,157,68,250,15,9,91,237,81,187,147,242,107,204,30,98,234,86,250,6,52,218,162,18,59,236,248,7,223,61,188,134,124,77,246,11,23,59,71,121,249,45,222,233,135,141,146,2,132,226,68,16,143,158,128,192,75,88,112,194,39,78,34,35,25,191,160,153,189,239,86,54,8,123,35,27,248,168,43,190,247,30,10,179,249,142,194,1,161,110,208,206,32,225,22,184,245,134,34,244,141,109,9,176,60,211,254,112,67,108,124,7,236,204,122,128,96,57,31,169,18,20,14,193,137,55,92,164,239,50,201,199,210,6,133,236,184,130,222,74,17,134,19,239,176,247,232,234,67,143,205,210,168,161,211,119,92,13,248,234,164,188,46,194,252,62,5,249,139,124,82,87,110,161,72,160,107,184,122,30,163,28,9,198,102,66,32,187,161,37,215,2,21,54,190,188,179,3,206,179,71,42,114,54,252,127,191,124,196,91,172,177,235,21,119,161,93,141,247,112,107,4,87,242,39,223,40,172,162,174,72,38,214,132,214,47,167,246,227,246,155,201,62,35,153,193,10,175,49,214,67,102,217,179,105,149,16,231,229,72,59,149,207,32,127,196,39,22,39,114,67,181,49,11,217,166,175,188,100,181,57,213,47,255,105,193,183,158,18,236,157,177,29,119,197,196,154,47,123,5,126,124,241,89,87,111,167,147,14,225,118,214,220,199,9,172,126,8,236,131,201,7,204,68,125,204,198,111,199,236,248,27,35,86,33,148,202,3,0,0 };
		}

		protected override void InitializeLocalizableStrings() {
			base.InitializeLocalizableStrings();
			SetLocalizableStringsDefInheritance();
			LocalizableStrings.Add(CreateValueIsTooBigLocalizableString());
		}

		protected virtual SchemaLocalizableString CreateValueIsTooBigLocalizableString() {
			SchemaLocalizableString localizableString = new SchemaLocalizableString() {
				UId = new Guid("418bc760-379c-d33e-f0b8-83aba63bdf38"),
				Name = "ValueIsTooBig",
				CreatedInPackageId = new Guid("3eb3d14f-f2de-464a-967a-222fa3fd6456"),
				CreatedInSchemaUId = new Guid("c15ae2d6-692a-4eda-9ee5-9e988be3a617"),
				ModifiedInSchemaUId = new Guid("c15ae2d6-692a-4eda-9ee5-9e988be3a617")
			};
			return localizableString;
		}

		#endregion

		#region Methods: Public

		public override void GetParentRealUIds(Collection<Guid> realUIds) {
			base.GetParentRealUIds(realUIds);
			realUIds.Add(new Guid("c15ae2d6-692a-4eda-9ee5-9e988be3a617"));
		}

		#endregion

	}

	#endregion

}

