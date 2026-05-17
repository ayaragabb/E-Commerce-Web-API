using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Shared.CommenResponses
{
    public class Result
    {
        private readonly List<Erorr> _erorrs = [];
        public bool IsSuccess => _erorrs.Count == 0;

        public bool IsFaliure => !IsSuccess;

        public IReadOnlyList<Erorr> Erorrs=> _erorrs;

        // 3 constructor base on number of error or success

        // for success
        protected Result() { }


        //for one Erorr
        protected Result(Erorr erorr)
        {
            _erorrs.Add(erorr);
        }


        // for more than one erorr as validation Erorrs
        protected Result(List<Erorr> erorrs)
        {
            _erorrs.AddRange(erorrs);
        }

        // factor methods 

        public static Result Ok => new Result();

        public static Result Fail(Erorr erorr) => new Result(erorr);

        public static Result Fail(List<Erorr> erorrs) => new Result(erorrs);
    }

    public class Result<TValue> : Result
    {
        private readonly TValue _value;//
        public TValue Value =>
            IsSuccess ? _value
            : throw new InvalidOperationException(
                "you cannot access the value in case of faliure");// If isSuccess set data in _value that set in Value Properity

        private Result(TValue value):base()
        {
            _value = value;
        }

        private Result(Erorr erorr) : base(erorr)
        {
            _value = default!;
        }

        private Result(List<Erorr> erorrs) : base(erorrs)
        {
            _value= default!;
        }

        public static Result<TValue> Ok(TValue value)=> new(value);

        public  static new Result<TValue> Fail(Erorr erorr) => new(erorr);

        public  static new Result<TValue> Fail(List<Erorr> erorrs)=> new(erorrs);


        public static implicit operator Result<TValue>(TValue value) => Ok(value);

        public static implicit operator Result<TValue> (Erorr erorr) => Fail(erorr);

        public static implicit operator Result<TValue>(List<Erorr> erorrs) => Fail(erorrs);
    }

   
}
