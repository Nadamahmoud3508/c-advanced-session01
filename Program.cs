namespace Assignment01S01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region q1
            //A Generic Class is a class that works with different data types using a type parameter T instead of specifying a fixed data type.
            //and we use it for:
            //1. Code reusability,compiler type checking, performance, and flexibility.
            #endregion

            #region q2
            Container<int> c1 = new Container<int>();
            c1.Add(10);
            Console.WriteLine(c1.Get());

            Container<string> c2 = new Container<string>();
            c2.Add("Hello");
            Console.WriteLine(c2.Get());
            #endregion

            #region q3
            //a multiple type parameter is a feature of generic classes that allows you to define a class with more than one type parameter, enabling it to work with multiple data types simultaneously.
            Pair<int, string> p1 = new Pair<int, string>(1, "Nada");

            p1.Display();
            #endregion

            #region q4 
            //generic methods are methods that are defined with type parameters, allowing them to work with different data types without the need for multiple method overloads.
            static void Swap<T>( ref T a,  ref T b)
            {
                T temp = a;
                a = b;
                b = temp;
            }

            int x = 10, y = 20;

            Swap<int>( ref x,  ref y);

            Console.WriteLine(x); 
            Console.WriteLine(y);
            #endregion

            #region q5
            static T FindMax<T>(T a, T b) where T : IComparable<T>
            {
                return a.CompareTo(b) > 0 ? a : b;
            }
            int result = FindMax<int>(10, 20);
            Console.WriteLine(result);
            #endregion

            #region q6
            //Generic Interface: An interface that uses a type parameter <T> to work with different data types.
            #endregion

            #region q7
            //struct constraints are used in generic programming to restrict the type parameter of a generic class or method to value types (structs) only.
            static void Print<T>(T value) where T : struct
            {
                Console.WriteLine(value);
            }
            Print<int>(10);
            Print<double>(5.5);
            #endregion

            #region q8
            //The class constraint specifies that the generic type T must be a reference type (such as string or objects).
            #endregion

            #region q9
            //The new() constraint specifies that the generic type T must have a public parameterless constructor.
            static T Create<T>() where T : new()
            {
                return new T();
            }
            Student s = Create<Student>();
            #endregion

            #region q10
            //The interface constraint specifies that the generic type T must implement a specific interface.
            static void print<T>(T item) where T : IComparable<T>
            {
                Console.WriteLine(item);
            }
            print<int>(10);
            print<string>("Hello");
            #endregion

            #region q11
            //The base class constraint specifies that the generic type T must inherit from a specific base class.
            static void PrintPerson<T>(T obj) where T : Person
            {
                obj.Display();
            }

            Student student1 = new Student();
            PrintPerson<Student>(student1);
            #endregion

            #region q12
            //Multiple constraints allow applying more than one constraint to a generic type T using where.
            static void pprint<T>(T obj)
             where T : Person, IComparable<T>, new()
            {
                Console.WriteLine(obj);
            }
            pprint<Student>(new Student());
            #endregion

            #region q13
            //The default keyword returns the default value of a generic type T.
            static T GetDefault<T>()
            {
                return default(T);
            }
            int n = GetDefault<int>();
            string m = GetDefault<string>();
            #endregion
        }
    }
}
