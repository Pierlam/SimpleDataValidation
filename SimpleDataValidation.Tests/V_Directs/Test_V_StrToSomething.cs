using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleDataValidation.Tests.V_Directs;

[TestClass]
public class Test_V_StrToSomething
{
    [TestMethod]
    public void StrToInt()
    {
        string errMsg;
        errMsg = V.StrToInt("field", "12");
        Assert.AreEqual(string.Empty, errMsg);

        errMsg = V.StrToInt("field", "-678");
        Assert.AreEqual(string.Empty, errMsg);

        errMsg = V.StrToInt("field", "j");
        Assert.AreEqual("field must be an integer", errMsg);

        errMsg = V.StrToInt("field", "12.34");
        Assert.AreEqual("field must be an integer", errMsg);

        errMsg = V.StrToInt("field", "johnjohnjohn", "Custom error message");
        Assert.AreEqual("Custom error message", errMsg);
    }

    [TestMethod]
    public void StrToUint()
    {
        string errMsg;
        errMsg = V.StrToUint("field", "12");
        Assert.AreEqual(string.Empty, errMsg);

        errMsg = V.StrToUint("field", "0");
        Assert.AreEqual(string.Empty, errMsg);

        errMsg = V.StrToUint("field", "j");
        Assert.AreEqual("field must be an unsigned integer", errMsg);

        errMsg = V.StrToUint("field", "-45");
        Assert.AreEqual("field must be an unsigned integer", errMsg);

        errMsg = V.StrToUint("field", "johnjohnjohn", "Custom error message");
        Assert.AreEqual("Custom error message", errMsg);
    }

    [TestMethod]
    public void StrToNumber()
    {
        string errMsg;
        errMsg = V.StrToNumber("field", "12");
        Assert.AreEqual(string.Empty, errMsg);

        errMsg = V.StrToNumber("field", "-678");
        Assert.AreEqual(string.Empty, errMsg);

        errMsg = V.StrToNumber("field", "12,45");
        Assert.AreEqual(string.Empty, errMsg);

        errMsg = V.StrToNumber("field", "12.45");
        Assert.AreEqual(string.Empty, errMsg);

        errMsg = V.StrToNumber("field", "j");
        Assert.AreEqual("field must be a number", errMsg);

        errMsg = V.StrToInt("field", "johnjohnjohn", "Custom error message");
        Assert.AreEqual("Custom error message", errMsg);
    }

}
