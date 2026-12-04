#!/usr/bin/perl
# verify-blocks.pl <root> <spec>
#
# Session 20261204-2106-app-convention-sweep, contract C1. Reads each file named in <spec> as raw
# bytes and counts how many times a block of whole lines occurs in it, anchored at the start of a
# line (file start or just after a LF). Prints one line per spec entry and a total.
#
# Spec format, one entry per line, TAB-separated, three fields:
#   <path relative to root>  <expected count>  <block>
# In <block>, \t is a TAB, \n is CRLF (a line terminator) and \\ is a backslash. Every block ends
# in \n, so it matches whole lines only. Lines starting with # and blank lines are ignored.
#
# Output: "PASS <n>/<n> <path> <label>" or "FAIL found=<n> want=<n> <path> <label>" per entry,
# where <label> is the block as encoded, cut at 120 characters, then "TOTAL PASS=<p> FAIL=<f>". A file that cannot be
# opened counts as found=0, so an expected-0 entry for a deleted file passes and an expected-1
# entry for a missing file fails.
use strict;
use warnings;

my ($root, $spec) = @ARGV;
die "usage: verify-blocks.pl <root> <spec>\n" unless defined $spec;

open my $sf, '<:raw', $spec or die "cannot open spec $spec\n";
my ($pass, $fail) = (0, 0);
my %cache;
while (my $line = <$sf>) {
	$line =~ s/\r?\n\z//;
	next if $line eq '' || $line =~ /^#/;
	my ($path, $want, $enc) = split /\t/, $line, 3;
	die "malformed spec line: $line\n" unless defined $enc && $want =~ /^\d+\z/;
	my $block = $enc;
	$block =~ s/\\(t|n|\\)/$1 eq 't' ? "\t" : $1 eq 'n' ? "\r\n" : "\\"/ge;
	unless (exists $cache{$path}) {
		my $text = '';
		if (open my $f, '<:raw', "$root/$path") {
			local $/;
			$text = <$f>;
			close $f;
		}
		$cache{$path} = $text;
	}
	my $text = $cache{$path};
	my $found = () = $text =~ /(?:\A|(?<=\n))\Q$block\E/g;
	my $label = length($enc) > 120 ? substr($enc, 0, 120) . '...' : $enc;
	if ($found == $want) {
		$pass++;
		print "PASS $found/$want $path $label\n";
	}
	else {
		$fail++;
		print "FAIL found=$found want=$want $path $label\n";
	}
}
close $sf;
print "TOTAL PASS=$pass FAIL=$fail\n";
