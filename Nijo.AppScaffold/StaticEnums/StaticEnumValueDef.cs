using Nijo.SchemaParsing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Nijo.CodeGenerating;

namespace Nijo.StaticEnums {
    /// <summary>
    /// 静的区分の値の定義
    /// </summary>
    internal class StaticEnumValueDef {

        internal StaticEnumValueDef(XElement xElement) {
            _xElement = xElement;
        }
        private readonly XElement _xElement;

        public string PhysicalName => _xElement.Name.LocalName;
        public string DisplayName => _xElement.GetDisplayName();
        public int EnumValue => int.Parse(_xElement.Attribute(StaticEnumKeyOption.ATTRIBUTE_NAME)?.Value ?? throw new InvalidOperationException());
    }
}
