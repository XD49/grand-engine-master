# python test2_check.py <cut1.npz> <test2.npz> <pieces.csv> : the checks of test1_check.py on the bent walls of test2.py
import sys,runpy,test2; test2.setup(sys.argv[1]); sys.modules['test1']=test2; runpy.run_path('test1_check.py',run_name='__main__')
