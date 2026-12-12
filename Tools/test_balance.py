"""Offline regression checks. Run with python Tools/test_balance.py."""
from copy import deepcopy
from pathlib import Path
import tempfile
import unittest
import balance as b
from compare_versions import comparison

class MatrixTests(unittest.TestCase):
    def setUp(self):
        folder=tempfile.TemporaryDirectory()
        self.addCleanup(folder.cleanup)
        self.old=Path(folder.name)/"old"
        self.new=Path(folder.name)/"new"
        case=dict(run="001",seed=45,focus=1,policy="historian",route="normal",difficulty="Normal")
        turn=dict(type="turn",run="001",turn=0,siege=True,siegeDay=0,changes=[],actions=[])
        self.rows=[
            dict(type="batch",format=1,cases=[case],revision=dict(build_files={"dll":"A"},tester={"runner":"A"})),
            dict(type="run",**case),turn,dict(turn,type="terminal-state",turn=1),
            dict(type="end",run="001",status="passed",issues=[],turns=1,cause="Defeat.",won=False,
                 siege_days=1,reached_siege=True,focus_opportunities={},final_stats={},elapsed=1),
            dict(type="summary")]
        self.write(self.old,self.rows)
        self.rows=deepcopy(self.rows)

    def write(self,path,records):
        with path.open("w",encoding="utf-8") as out:
            for r in records:b.emit(out,r)

    def check(self):
        self.write(self.new,self.rows)
        return comparison(self.old,self.new)

    def test_timing_and_build_may_differ(self):
        self.rows[0]["revision"]["build_files"]["dll"]="B"
        self.rows[-2]["elapsed"]=9
        self.assertEqual(self.check()["changes"],[])

    def test_turn_and_first_field(self):
        self.rows[2]["changes"]=[dict(field="iHungerDays",value="1")]
        report=self.check()
        self.assertEqual(report["overall"]["hunger_cases"],[0,1])
        self.assertEqual(report["changes"][0]["first_difference"],0)
        self.assertIn(".iHungerDays",report["changes"][0]["first_detail"])
        self.assertIsNone(report["overall"]["seed_bootstrap_95"])

    def test_incomplete(self):
        self.rows.pop()
        with self.assertRaises(ValueError):self.check()

    def test_failed(self):
        self.rows[-2]["status"]="failed"
        with self.assertRaises(ValueError):self.check()

    def test_tester(self):
        self.rows[0]["revision"]["tester"]["runner"]="B"
        with self.assertRaises(ValueError):self.check()

    def test_unmatched(self):
        self.rows[0]["cases"][0]["seed"]=self.rows[1]["seed"]=46
        with self.assertRaises(ValueError):self.check()

    def test_policy_matrix(self):
        args=b.argparse.Namespace(seeds="1,2",master_seed=None,focus=None,route="normal",policy="machiavelli")
        panel=b.matrix(args)
        self.assertEqual(len(panel["cases"]),40)
        self.assertEqual(len({(c["focus"],b.match_key(c)) for c in panel["cases"]}),40)
        self.assertEqual(b.strategies(panel,{}),[])

    def test_final_stand(self):
        self.assertEqual(b.ending_id("The Ottoman host breaks. Wave 3: 16,195 losses."),"final-stand-win")

if __name__=="__main__":unittest.main()
